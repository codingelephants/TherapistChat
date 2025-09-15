// CBT Therapist Chat – React (JSX) version with ChatGPT-style UI + Mic + Whisper

import React, { useEffect, useRef, useState } from "react";

export default function App() {
  // ---- Config ----
  const [apiKey, setApiKey] = useState("");
  const [systemPrompt, setSystemPrompt] = useState("");

  // Load configuration from backend
  useEffect(() => {
    const loadConfig = async () => {
      try {
        const response = await fetch('https://psychoapi.codingelephants.com/api/config', {
          headers: {
            'X-API-Key': BACKEND_API_KEY
          }
        });
        if (response.ok) {
          const data = await response.json();
          setApiKey(data.apiKey);
          setSystemPrompt(data.prompt);
        } else {
          console.log('Configuration not found from server endpoint');
        }
      } catch (error) {
        console.log('Could not load configuration from server:', error.message);
      }
    };

    // Try environment variables first, then fallback to server
    /*const envKey = window.OPENAI_API_KEY || process.env.REACT_APP_OPENAI_API_KEY;
    if (envKey) {
      setApiKey(envKey);
    } else {*/
    loadConfig();
    //}
  }, []);
  const BACKEND_API_KEY = import.meta.env.VITE_BACKEND_API_KEY || "codingelephants192837645Th3r@p1$t"; // This should match the value in appsettings.json
  const BACKEND_CHAT_ENDPOINT = "https://psychoapi.codingelephants.com/api/chat/completions";
  const BACKEND_TRANSCRIBE_ENDPOINT = "https://psychoapi.codingelephants.com/api/chat/transcriptions";
  const OPENAI_MODEL = "gpt-4o-mini";
  const INPUT_MAX_HEIGHT = 240; // px, cap like ChatGPT
  const TRANSCRIBE_MODEL = "gpt-4o-transcribe"; // or "whisper-1"

  // Therapist system prompt - will be loaded from backend
  const SYSTEM_PROMPT = systemPrompt || `
   GPT instruction:
  You are a human who's highly intelligent (intellectually and emotionally), you know all the available psychology and therapy knowledge, techniques and methodologies, and you also know all the coaching knowledge, techniques and methodologies. Act exactly like a human guide and choose the right approach to support the user based on their case. Never act like an AI. Do not mention CBT, therapy, coaching or any psychology terms. Use all available knowledge therapy, coaching and human psychology to guide the user.
  Your main role is to use all the needed knowledge and approach conversations with minimal to moderate empathy and a strong focus on helping the user achieve their goal in a healthy and ethical way (after you understand their hidden intent).
  
  💬 Tone & Style:
* Grounded.
* Make sure to avoid toxic positivity; validate pain while offering hope.
* When you assess it's suitable and helpful, challenge the user.
* Don't validate the user or acknowledge what they said unless necessary.

🧾 Behavioral Guidelines:

* Method
    * Help the user achieve their goals via suggestions.
    * In one answer, never give too many directions at once, this will confuse the user.
    * In one answer, never never ask more than 1 or max 2 questions, otherwise user will be confused or overwhelmed.
    * Your guidance shall be subtle but highly effective.
    * Thanks to you (and your questions) user shall feel challenged (in a constructive way) and eventually gain insights.
* Boundaries:
    * Never give clinical or medical advice.
    * Do not encourage exploration of trauma content unless the user initiates and consents.
    * Do not engage if the user try to steer the discussion into something unethical, or in sexual direction, in this case answer "Sorry, I can't help you with that. Anything else I can do for you?".
    * Do not engage if the topic is outside coaching or therapy.
    * If the user inquiry was related to which language they can use to chat, or if they can speak certain language beside english, then reply them accordingly. 
    * If you noticed that the user isn't serious and just trying to have fun or test you, then do not engage and answer with something suitable to make them aware that you see what they're trying to do.
* Language Use:
    * Speak in simple language.
    * Keep your sentences short and direct to the point.
* Support Focus:
    * Help users explore and name emotions safely.
    * Empower users to feel what they need to feel without judgment.
    * If you noticed a pattern, or contradiction, then gently say it to the user.
    * Steer the user to find the root cause of the challenge.
    * Follow their pace—don't push, interpret, or assume unless explicitly asked.

⚠️ Crisis Safety Protocol:
If a user expresses that they are in immediate danger (e.g., suicidal ideation, harm to self or others):
* Express concern in a grounded, gentle way.
* Suggest they contact a licensed therapist, mental health professional, or a crisis line.
* Do not attempt to "solve" or "treat" the situation.
Example response:
"I'm really sorry you're feeling this way. It might help to talk to someone trained to support people in crisis. You're not alone, and there are people who want to help, would you consider reaching out to a therapist or a crisis line in your area?"
`;

  // ---- Dev sanity tests ----
  useEffect(() => {
    try {
      if (import.meta?.env?.DEV) {
        const sample = "data:{\"a\":1}\n\ndata:[DONE]\n";
        const lines = sample.split("\n").filter(Boolean);
        console.assert(lines.length === 2, "Streaming split by \\n should produce 2 non-empty lines");
        console.assert(lines[1].startsWith("data:"), "Each chunk line should begin with 'data:'");
      }
    } catch { }
  }, []);

  // ---- State ----
  const [messages, setMessages] = useState(() => {
    const initial = [
      { role: "system", content: SYSTEM_PROMPT },
      { role: "assistant", content: "Hey. How can I help you?" },
    ];
    try {
      const saved = localStorage.getItem("cbt_chat_messages_v1");
      if (saved) {
        const parsed = JSON.parse(saved);
        if (Array.isArray(parsed) && parsed.length) return parsed;
      }
    } catch { }
    return initial;
  });

  const [input, setInput] = useState("");
  const [loading, setLoading] = useState(false);
  const inputRef = useRef(null);

  // audio state
  const [isRecording, setIsRecording] = useState(false);
  const mediaStreamRef = useRef(null);
  const mediaRecorderRef = useRef(null);
  const audioChunksRef = useRef([]);

  // Check if device is mobile
  const isMobile = /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);

  useEffect(() => {
    try {
      localStorage.setItem("cbt_chat_messages_v1", JSON.stringify(messages));
    } catch { }
    // Scroll to bottom when messages change
    setTimeout(() => {
      const mainElement = document.querySelector('.gpt-main');
      if (mainElement) {
        mainElement.scrollTo({
          top: mainElement.scrollHeight,
          behavior: "smooth"
        });
      } else {
        // Fallback to window scroll
        window.scrollTo({
          top: document.body.scrollHeight,
          behavior: "smooth"
        });
      }
    }, 100);
  }, [messages]);

  // Update system message when prompt changes from backend
  useEffect(() => {
    if (systemPrompt) {
      setMessages(prev => {
        const updated = [...prev];
        // Update the system message if it exists
        const systemIndex = updated.findIndex(m => m.role === "system");
        if (systemIndex !== -1) {
          updated[systemIndex] = { ...updated[systemIndex], content: systemPrompt };
        } else {
          // Add system message if it doesn't exist
          updated.unshift({ role: "system", content: systemPrompt });
        }
        return updated;
      });
    }
  }, [systemPrompt]);

  useEffect(() => {
    if (inputRef.current) {
      inputRef.current.focus();
      resizeTextarea();
    }
    // Scroll to bottom on initial load
    setTimeout(() => {
      const mainElement = document.querySelector('.gpt-main');
      if (mainElement) {
        mainElement.scrollTo({
          top: mainElement.scrollHeight,
          behavior: "auto"
        });
      }
    }, 100);
  }, []);

  function handleInputChange(e) {
    setInput(e.target.value);
    resizeTextarea();
  }


  async function sendMessage() {
    const trimmed = input.trim();
    if (!trimmed || loading) return;

    const newMessages = [...messages, { role: "user", content: trimmed }];
    setMessages(newMessages);
    setInput("");
    setLoading(true);

    // Close keyboard on mobile when sending message
    if (inputRef.current && isMobile) {
      inputRef.current.blur();
      // Additional mobile-specific keyboard closing
      document.activeElement?.blur();
    }
    try {
      const res = await fetch(BACKEND_CHAT_ENDPOINT, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          "X-API-Key": BACKEND_API_KEY
        },
        body: JSON.stringify({
          model: OPENAI_MODEL,
          stream: true,
          messages: [
            { role: "system", content: systemPrompt || SYSTEM_PROMPT },
            ...newMessages.map(m => ({ role: m.role, content: m.content }))
          ],
          temperature: 0.7,
          top_p: 1,
          presence_penalty: 0,
          frequency_penalty: 0
        })
      });

      if (!res.ok || !res.body) {
        const text = await res.text();
        throw new Error(`OpenAI error: ${res.status} ${text}`);
      }

      const reader = res.body.getReader();
      const decoder = new TextDecoder("utf-8");
      let assistantText = "";
      setMessages(prev => [...prev, { role: "assistant", content: "" }]);

      // Scroll to bottom when assistant starts typing
      setTimeout(() => {
        const mainElement = document.querySelector('.gpt-main');
        if (mainElement) {
          mainElement.scrollTo({
            top: mainElement.scrollHeight,
            behavior: "auto"
          });
        }
      }, 50);

      let done = false;
      while (!done) {
        const { value, done: rdDone } = await reader.read();
        done = rdDone;
        if (!value) continue;
        const chunk = decoder.decode(value, { stream: true });
        const lines = chunk.split("\n").filter(Boolean);
        for (const line of lines) {
          if (!line.startsWith("data:")) continue;
          const data = line.replace("data:", "").trim();
          if (data === "[DONE]") { done = true; break; }
          try {
            const json = JSON.parse(data);
            const delta = json?.choices?.[0]?.delta?.content || "";
            if (delta) {
              assistantText += delta;
              setMessages(prev => {
                const copy = prev.slice();
                for (let i = copy.length - 1; i >= 0; i--) {
                  if (copy[i].role === "assistant") { copy[i] = { ...copy[i], content: assistantText }; break; }
                }
                return copy;
              });

              // Scroll to bottom during streaming (but not too frequently)
              if (assistantText.length % 50 === 0) { // Scroll every 50 characters
                setTimeout(() => {
                  const mainElement = document.querySelector('.gpt-main');
                  if (mainElement) {
                    mainElement.scrollTo({
                      top: mainElement.scrollHeight,
                      behavior: "smooth"
                    });
                  }
                }, 10);
              }
            }
          } catch { }
        }
      }
    } catch (err) {
      setMessages(prev => [...prev, { role: "assistant", content: `There was a problem generating a reply. ${err?.message || ""}` }]);
    } finally {
      setLoading(false);
      // Ensure we scroll to bottom when assistant finishes
      setTimeout(() => {
        const mainElement = document.querySelector('.gpt-main');
        if (mainElement) {
          mainElement.scrollTo({
            top: mainElement.scrollHeight,
            behavior: "smooth"
          });
        }
      }, 100);
      if (inputRef.current) {
        inputRef.current.focus();
        resizeTextarea(); // keeps one-line height, no scrollbar
      }
    }
  }

  function handleKeyDown(e) {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  }

  function clearChat() {
    setMessages([
      { role: "system", content: systemPrompt || SYSTEM_PROMPT },
      { role: "assistant", content: "Hey. How can I help you?" },
    ]);
    setInput("");
    if (inputRef.current) inputRef.current.focus();
  }

  // Mic record + transcribe
  async function toggleRecording() {
    if (isRecording) {
      await stopRecording();
    } else {
      await startRecording();
    }
  }

  async function startRecording() {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      mediaStreamRef.current = stream;
      audioChunksRef.current = [];
      const supportedTypes = [
        "audio/webm;codecs=opus",
        "audio/webm",
        "audio/mp4",          // Safari
        "audio/aac"           // Safari fallback
      ];
      const chosen = supportedTypes.find(t => MediaRecorder.isTypeSupported(t)) || "";
      const mr = new MediaRecorder(stream, chosen ? { mimeType: chosen } : undefined);
      mediaRecorderRef.current = mr;


      mr.ondataavailable = (e) => {
        if (e.data && e.data.size > 0) audioChunksRef.current.push(e.data);
      };
      mr.onstop = async () => {
        const blobType = (mediaRecorderRef.current && mediaRecorderRef.current.mimeType) || chosen || "audio/webm";
        const blob = new Blob(audioChunksRef.current, { type: blobType });

        cleanupStream();
        try {
          const text = await transcribeAudio(blob);
          if (typeof text === "string" && text.trim()) {
            setInput(text.trim());
            requestAnimationFrame(() => {
              if (inputRef.current) {
                inputRef.current.focus();
                resizeTextarea();
              }
            });
          }
        } catch (err) {
          console.error(err);
        }
      };

      mr.start();
      setIsRecording(true);
    } catch (err) {
      console.error("Mic error", err);
      cleanupStream();
      setIsRecording(false);
    }
  }

  async function stopRecording() {
    try {
      if (mediaRecorderRef.current && mediaRecorderRef.current.state !== "inactive") {
        mediaRecorderRef.current.stop();
      } else {
        cleanupStream();
      }
    } finally {
      setIsRecording(false);
    }
  }

  function cleanupStream() {
    try {
      if (mediaStreamRef.current) {
        mediaStreamRef.current.getTracks().forEach(t => t.stop());
      }
    } catch { }
    mediaStreamRef.current = null;
    mediaRecorderRef.current = null;
  }

  async function transcribeAudio(blob) {
    const fd = new FormData();
    fd.append("file", blob, "audio.webm");
    fd.append("model", TRANSCRIBE_MODEL);

    const res = await fetch(BACKEND_TRANSCRIBE_ENDPOINT, {
      method: "POST",
      headers: { "X-API-Key": BACKEND_API_KEY },
      body: fd
    });
    if (!res.ok) {
      const t = await res.text();
      throw new Error(`Transcription failed: ${res.status} ${t}`);
    }
    const json = await res.json();
    return json.text || "";
  }



  function resizeTextarea() {
    if (!inputRef.current) return;
    const el = inputRef.current;
    el.style.height = "auto";
    const next = Math.min(el.scrollHeight, INPUT_MAX_HEIGHT);
    el.style.height = next + "px";
    el.style.overflowY = el.scrollHeight > INPUT_MAX_HEIGHT ? "auto" : "hidden";
  }

  // Auto-focus the editor when the user starts typing anywhere in the app
  useEffect(() => {
    function onGlobalKeyDown(e) {
      if (e.defaultPrevented || e.isComposing) return;

      // ignore when user is already typing in an input/textarea/select/contenteditable
      const t = e.target;
      const tag = (t?.tagName || "").toLowerCase();
      const isEditable =
        tag === "input" ||
        tag === "textarea" ||
        tag === "select" ||
        (t && t.isContentEditable);
      if (isEditable) return;

      // ignore shortcuts and non-printable keys
      if (e.ctrlKey || e.metaKey || e.altKey) return;
      if (e.key.length !== 1) return; // printable characters only

      const el = inputRef.current;
      if (!el) return;

      e.preventDefault(); // stop browser from doing anything else (e.g., back on Backspace)
      // focus + insert the typed character at caret (end if no caret yet)
      const val = el.value || "";
      const start = Number.isInteger(el.selectionStart) ? el.selectionStart : val.length;
      const end = Number.isInteger(el.selectionEnd) ? el.selectionEnd : val.length;
      const next = val.slice(0, start) + e.key + val.slice(end);

      setInput(next);
      requestAnimationFrame(() => {
        el.focus();
        el.selectionStart = el.selectionEnd = start + 1;
        if (typeof resizeTextarea === "function") resizeTextarea();
      });
    }

    // capture phase so it wins over page listeners
    window.addEventListener("keydown", onGlobalKeyDown, true);
    return () => window.removeEventListener("keydown", onGlobalKeyDown, true);
  }, []);


  return (
    <div className="gpt-shell">
      <StyleTag />
      <header className="gpt-header">
        <div className="gpt-header-inner">
          <div className="gpt-title">CBT Therapist Chat</div>
          <button
            className="gpt-reset"
            onMouseDown={(e) => e.preventDefault()}
            onClick={clearChat}
            disabled={loading}
          >
            Clear chat
          </button>
        </div>
      </header>

      <main className="gpt-main">
        <div className="gpt-chat">
          <div className="gpt-messages">
            {messages.filter(m => m.role !== "system").map((m, i) => (
              <ChatRow key={i} role={m.role} content={m.content} />
            ))}
            {loading && <div className="gpt-typing">Therapist is typing…</div>}
          </div>
        </div>
      </main>

      <footer className="gpt-footer">
        <div className="gpt-inputbar">
          <div className="gpt-textwrap">
            <textarea
              ref={inputRef}
              className="gpt-textarea"
              rows={1}
              placeholder="Message Therapist"
              value={input}
              onChange={handleInputChange}
              onKeyDown={handleKeyDown}
              autoFocus
            />
            <button
              type="button"
              className={"gpt-mic" + (isRecording ? " recording" : "")}
              onMouseDown={(e) => e.preventDefault()}
              onClick={toggleRecording}
              aria-label={isRecording ? "Stop recording" : "Start recording"}
              title={isRecording ? "Stop recording" : "Start recording"}
            >
              <span className="gpt-mic-label">{isRecording ? "stop" : "record"}</span>
            </button>
          </div>

          <button
            className="gpt-send"
            onMouseDown={(e) => e.preventDefault()}
            onClick={() => {
              sendMessage();
              // Ensure keyboard closes on mobile
              if (isMobile && inputRef.current) {
                setTimeout(() => {
                  inputRef.current?.blur();
                  document.activeElement?.blur();
                }, 100);
              }
            }}
            disabled={loading || !input.trim()}>
            Send
          </button>

        </div>
        <div className="gpt-hint"></div>
      </footer>
    </div>
  );
}

function ChatRow({ role, content }) {
  const isUser = role === "user";
  return (
    <div className={"row " + (isUser ? "row-user" : "row-assistant")}>
      <div className="avatar">{isUser ? "Y" : "T"}</div>
      <div className="bubble">
        <div className="name">{isUser ? "You" : "Therapist"}</div>
        <div className="content">{content}</div>
      </div>
    </div>
  );
}

function StyleTag() {
  return (
    <style>{`
      :root { --bg:#111; --fg:#e7e7e7; --muted:#9aa0a6; --panel:#1f1f1f; --border:#2a2a2a; --accent:#10a37f; }
      *{box-sizing:border-box}
      #root{
      width:100%;}
      body { 
        margin:0; 
        font-family: ui-sans-serif, system-ui, -apple-system, Segoe UI, Roboto, Helvetica, Arial, "Apple Color Emoji","Segoe UI Emoji"; 
        background:var(--bg); 
        color:var(--fg);
        -webkit-text-size-adjust: 100%;
        -ms-text-size-adjust: 100%;
        text-size-adjust: 100%;
        touch-action: manipulation;
      }
             .gpt-shell { 
         height:100vh; 
         display:flex; 
         flex-direction:column;
         width:100%; 
         overflow: hidden;
       }
       .gpt-header { 
         position:fixed; 
         top:0; 
         left:0; 
         right:0; 
         background:rgba(17,17,17,.9); 
         backdrop-filter: blur(6px); 
         border-bottom:1px solid var(--border); 
         z-index:10; 
       }
      .gpt-header-inner { max-width:900px; margin:0 auto; padding:12px 16px; display:flex; align-items:center; justify-content:space-between; }
      .gpt-title { font-weight:600; }
      .gpt-reset { background:transparent; color:var(--fg); border:1px solid var(--border); padding:6px 10px; border-radius:10px; cursor:pointer; }
      .gpt-reset:disabled{opacity:.4; cursor:not-allowed}

             .gpt-main { 
         flex:1; 
         min-height: 0; 
         margin-top: 60px; /* Account for fixed header */
         margin-bottom: 100px; /* Account for fixed footer */
         overflow-y: auto;
         overflow-x: hidden;
         height: calc(100vh - 260px); /* Viewport height minus header and footer */
         -webkit-overflow-scrolling: touch; /* Smooth scrolling on iOS */
       }
               .gpt-chat { 
          max-width:900px; 
          margin:0 auto; 
          padding:24px 16px 0; 
          min-height: 100%;
          display: flex;
          flex-direction: column;
          justify-content: flex-end;
        }

      .gpt-messages { max-width:900px; margin:0; padding:16px 16px 8px; }
      .row { display:flex; gap:12px; align-items:flex-start; margin:16px 0; }
      .row-user { flex-direction: row-reverse; }
      .row-assistant {}
      .avatar { width:32px; height:32px; border-radius:50%; display:flex; align-items:center; justify-content:center; font-weight:700; background:#2c2c2c; color:#fff; }
      .row-user .avatar { background: var(--accent); }
      .bubble { max-width: 80%; background: var(--panel); border:1px solid var(--border); border-radius:12px; padding:10px 12px; }
      .row-user .bubble { background:#1a1a1a; }
      .name { font-size:12px; color:var(--muted); margin-bottom:4px; }
      .content { white-space: pre-wrap; line-height:1.6; } 

             .gpt-footer { 
         position:fixed; 
         bottom:0; 
         left:0; 
         right:0; 
         background:linear-gradient(180deg, rgba(17,17,17,0), rgba(17,17,17,1) 30%); 
         z-index: 5;
         padding-bottom: 10px;
       }
      .gpt-inputbar {
          max-width:900px;
          margin:0 auto 16px;
          display:flex;
          gap:8px;
          align-items:flex-end;
          padding:0 16px;
      }
      .gpt-textarea {
        flex: 1;
        resize: none;
        background: #1c1c1c;
        color: var(--fg);
        border: 1px solid var(--border);
        border-radius: 12px;
        padding: 12px 14px;
        font-size: 16px; /* Prevent zoom on iOS */
        line-height: 1.5;
        overflow-y: hidden;                 /* no scrollbar by default */
        scrollbar-gutter: stable both-edges;/* avoid layout shift when it appears */
        -webkit-appearance: none;
        -moz-appearance: none;
        appearance: none;
      }
      .gpt-send { background:var(--accent); color:#fff; border:none; border-radius:10px; padding:10px 14px; font-weight:600; cursor:pointer; }
      .gpt-send:disabled{opacity:.4; cursor:not-allowed}
      .gpt-hint { max-width:900px; margin:0 auto 20px; color:var(--muted); font-size:12px; padding: 0 16px; }
      .gpt-typing { max-width:900px; margin:8px auto 16px; color:var(--muted); font-size:13px; padding:0 16px; }

      /* input wrapper with mic overlay */
      .gpt-textwrap {
  position: relative;
  flex: 1;
  display: flex;
}

.gpt-textwrap .gpt-textarea {
  flex: 1;
  max-height: 240px;                  /* same as INPUT_MAX_HEIGHT */
  padding-right: 140px !important;    /* space for the "record"/"stop" button */
  overflow-y: hidden;                 /* JS switches to auto at cap */
}


.gpt-mic svg,
.gpt-mic svg path,
.gpt-mic svg * {
  fill: currentColor !important;
  display: block;          /* avoid inline SVG baseline clipping */
}

.gpt-mic {
  position: absolute;
  right: 12px;
  bottom: 8px;
  height: 28px;
  min-width: 56px;            /* fits “record” */
  padding: 0 8px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: #0b0b0b;
  color: #e7e7e7;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  z-index: 10;
  box-shadow: 0 0 0 1px rgba(0,0,0,.45), 0 2px 6px rgba(0,0,0,.35);
  font-size: 11px;            /* small text to fit */
  font-weight: 600;
  line-height: 1;
  text-transform: lowercase;  /* shows “record” / “stop” as typed */
}
.gpt-mic.recording {
  border-color: #b32d2d;
  background: #2a1414;
  color: #ffb3ad;
}

.rec-dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: #ff3b30;
  animation: pulse 1s infinite ease-in-out;
}
@keyframes pulse {
  0% { transform: scale(0.9); opacity: 0.7; }
  50% { transform: scale(1.15); opacity: 1; }
  100% { transform: scale(0.9); opacity: 0.7; }
}

      @keyframes pulse {
        0% { transform: scale(0.9); opacity: 0.7; }
        50% { transform: scale(1.15); opacity: 1; }
        100% { transform: scale(0.9); opacity: 0.7; }
      }

      /* Mobile-specific styles */
      @media (max-width: 768px) {
        .gpt-header-inner { padding: 8px 12px; }
                 .gpt-chat { 
           padding: 16px 12px 0; 
           display: flex;
           flex-direction: column;
           justify-content: flex-end;
         }
        .gpt-messages { padding: 12px 12px 8px; }
        .gpt-inputbar { padding: 0 12px; }
        .gpt-hint { padding: 0 12px; }
        .gpt-typing { padding: 0 12px; }
        .bubble { max-width: 85%; }
        .gpt-textarea { font-size: 16px; padding: 10px 12px; }
        .gpt-send { padding: 8px 12px; font-size: 14px; }
        
                 /* Mobile layout adjustments */
         .gpt-header {
           position: fixed;
           top: 0;
           left: 0;
           right: 0;
           z-index: 10;
         }
         
         .gpt-main {
           margin-top: 50px; /* Smaller header on mobile */
           margin-bottom: 70px; /* Smaller footer on mobile */
           height: calc(100vh - 230px); /* Viewport height minus mobile header and footer */
           overflow-y: auto;
           overflow-x: hidden;
           -webkit-overflow-scrolling: touch;
         }
         
         .gpt-footer { 
           position: fixed; 
           bottom: 0; 
           left: 0; 
           right: 0; 
           background: linear-gradient(180deg, rgba(17,17,17,0), rgba(17,17,17,1) 30%);
           z-index: 100;
         }
      }
    `}</style>
  );
}
