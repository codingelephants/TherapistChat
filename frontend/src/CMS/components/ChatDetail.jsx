import React, { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { format } from 'date-fns';
import ReactMarkdown from 'react-markdown';
import {
  ArrowLeft,
  User,
  MessageSquare,
  Calendar,
  Clock,
  Bot,
  User as UserIcon
} from 'lucide-react';

const API_BASE_URL = 'https://psychoapi.codingelephants.com/api';

function ChatDetail() {
  const { chatId } = useParams();
  const [chat, setChat] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    if (chatId) {
      fetchChatDetail();
    }
  }, [chatId]);

  const fetchChatDetail = async () => {
    try {
      const token = localStorage.getItem('adminToken');
      const response = await fetch(`${API_BASE_URL}/admin/chats/${chatId}`, {
        headers: {
          'Authorization': `Bearer ${token}`
        }
      });

      if (response.ok) {
        const data = await response.json();
        setChat(data);
      } else {
        setError('Failed to load chat details');
      }
    } catch (err) {
      setError('Network error');
    } finally {
      setLoading(false);
    }
  };

  const formatDate = (dateString) => {
    try {
      return format(new Date(dateString), 'MMM dd, yyyy HH:mm:ss');
    } catch {
      return 'Invalid date';
    }
  };

  const formatRelativeTime = (dateString) => {
    try {
      const date = new Date(dateString);
      const now = new Date();
      const diffInMinutes = Math.floor((now - date) / (1000 * 60));

      if (diffInMinutes < 1) return 'Just now';
      if (diffInMinutes < 60) return `${diffInMinutes}m ago`;
      if (diffInMinutes < 1440) return `${Math.floor(diffInMinutes / 60)}h ago`;
      return `${Math.floor(diffInMinutes / 1440)}d ago`;
    } catch {
      return 'Unknown';
    }
  };

  if (loading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '400px' }}>
        <div className="loading-spinner"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div style={{
        display: 'flex',
        flexDirection: 'column',
        justifyContent: 'center',
        alignItems: 'center',
        height: '400px',
        color: 'var(--error)'
      }}>
        <p>{error}</p>
        <Link to="../chats" className="back-btn" style={{ marginTop: '16px' }}>
          <ArrowLeft size={16} />
          Back to Chats
        </Link>
      </div>
    );
  }

  if (!chat) {
    return (
      <div style={{
        display: 'flex',
        flexDirection: 'column',
        justifyContent: 'center',
        alignItems: 'center',
        height: '400px',
        color: 'var(--text-secondary)'
      }}>
        <p>Chat not found</p>
        <Link to="../chats" className="back-btn" style={{ marginTop: '16px' }}>
          <ArrowLeft size={16} />
          Back to Chats
        </Link>
      </div>
    );
  }

  return (
    <div>
      <div className="chat-detail-header">
        <div>
          <h1 className="chat-detail-title">Chat Details</h1>
          <p style={{ color: 'var(--text-secondary)', marginTop: '4px' }}>
            Conversation with {chat.user.name}
          </p>
        </div>
        <Link to="../chats" className="back-btn">
          <ArrowLeft size={16} />
          Back to Chats
        </Link>
      </div>

      {/* User Information */}
      <div className="user-info">
        <h2 className="user-info-title">User Information</h2>
        <div className="user-details">
          <div className="user-detail">
            <span className="user-detail-label">Name</span>
            <span className="user-detail-value">{chat.user.name}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">Email</span>
            <span className="user-detail-value">{chat.user.email || 'Not provided'}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">User Since</span>
            <span className="user-detail-value">{formatDate(chat.user.createdAt)}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">Last Active</span>
            <span className="user-detail-value">
              {chat.user.lastActiveAt ? formatDate(chat.user.lastActiveAt) : 'Never'}
            </span>
          </div>
        </div>
      </div>

      {/* Chat Information */}
      <div style={{
        backgroundColor: 'var(--bg-secondary)',
        border: '1px solid var(--border-color)',
        borderRadius: '12px',
        padding: '20px',
        marginBottom: '24px'
      }}>
        <h2 style={{
          fontSize: '18px',
          fontWeight: '600',
          color: 'var(--text-primary)',
          marginBottom: '16px'
        }}>
          Chat Information
        </h2>

        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          gap: '16px'
        }}>
          <div className="user-detail">
            <span className="user-detail-label">Chat Started</span>
            <span className="user-detail-value">{formatDate(chat.createdAt)}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">Last Updated</span>
            <span className="user-detail-value">{formatDate(chat.updatedAt)}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">Total Messages</span>
            <span className="user-detail-value">{chat.messages.length}</span>
          </div>
          <div className="user-detail">
            <span className="user-detail-label">Duration</span>
            <span className="user-detail-value">
              {formatRelativeTime(chat.createdAt)}
            </span>
          </div>
        </div>
      </div>

      {/* Messages */}
      <div className="messages-container">
        <h2 className="messages-header">
          Conversation ({chat.messages.length} messages)
        </h2>

        {chat.messages.length === 0 ? (
          <div style={{
            textAlign: 'center',
            padding: '40px 20px',
            color: 'var(--text-secondary)'
          }}>
            <MessageSquare size={48} style={{ marginBottom: '16px', opacity: 0.5 }} />
            <p>No messages in this conversation yet.</p>
          </div>
        ) : (
          <div className="messages-list">
            {chat.messages.map((message, index) => (
              <div
                key={message.id}
                className={`message-item ${message.role === 'user' ? 'message-user' : 'message-assistant'
                  }`}
              >
                <div className="message-header">
                  <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                    {message.role === 'user' ? (
                      <UserIcon size={16} />
                    ) : (
                      <Bot size={16} />
                    )}
                    <span className="message-role">
                      {message.role === 'user' ? 'User' : 'AI Assistant'}
                    </span>
                  </div>
                  <span className="message-time">
                    {formatDate(message.createdAt)}
                  </span>
                </div>

                <div className="message-content">
                  {message.role === 'assistant' ? (
                    <ReactMarkdown>{message.content}</ReactMarkdown>
                  ) : (
                    <div style={{ whiteSpace: 'pre-wrap' }}>{message.content}</div>
                  )}
                </div>

                {(message.model || message.temperature) && (
                  <div className="message-meta">
                    {message.model && (
                      <span>Model: {message.model}</span>
                    )}
                    {message.temperature && (
                      <span>Temperature: {message.temperature}</span>
                    )}
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}

export default ChatDetail;

