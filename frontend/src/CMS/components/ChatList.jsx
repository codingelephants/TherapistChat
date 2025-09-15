import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { format } from 'date-fns';
import {
  Search,
  MessageSquare,
  User,
  Calendar,
  Filter
} from 'lucide-react';

const API_BASE_URL = 'https://psychoapi.codingelephants.com/api';

function ChatList() {
  const [chats, setChats] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [filteredChats, setFilteredChats] = useState([]);

  useEffect(() => {
    fetchChats();
  }, []);

  useEffect(() => {
    filterChats();
  }, [chats, searchTerm]);

  const fetchChats = async () => {
    try {
      const token = localStorage.getItem('adminToken');
      if (!token) {
        setError('No authentication token found. Please log in again.');
        setLoading(false);
        return;
      }

      const response = await fetch(`${API_BASE_URL}/admin/chats?count=100`, {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (response.ok) {
        const data = await response.json();
        // Ensure data is an array
        if (Array.isArray(data)) {
          setChats(data);
        } else {
          console.warn('Expected array but got:', typeof data, data);
          setChats([]);
        }
      } else if (response.status === 401) {
        setError('Authentication failed. Please log in again.');
        localStorage.removeItem('adminToken');
      } else {
        const errorText = await response.text();
        setError(`Failed to load chats: ${response.status} ${errorText}`);
      }
    } catch (err) {
      console.error('ChatList fetch error:', err);
      setError(`Network error: ${err.message}`);
    } finally {
      setLoading(false);
    }
  };

  const filterChats = () => {
    if (!searchTerm.trim()) {
      setFilteredChats(chats || []);
      return;
    }

    if (!Array.isArray(chats)) {
      setFilteredChats([]);
      return;
    }

    const filtered = chats.filter(chat => {
      if (!chat || typeof chat !== 'object') return false;

      const searchLower = searchTerm.toLowerCase();
      return (
        (chat.userName && chat.userName.toLowerCase().includes(searchLower)) ||
        (chat.userEmail && chat.userEmail.toLowerCase().includes(searchLower)) ||
        (chat.title && chat.title.toLowerCase().includes(searchLower)) ||
        (chat.lastMessage && chat.lastMessage.toLowerCase().includes(searchLower))
      );
    });

    setFilteredChats(filtered);
  };

  const formatDate = (dateString) => {
    try {
      return format(new Date(dateString), 'MMM dd, yyyy HH:mm');
    } catch {
      return 'Invalid date';
    }
  };

  const truncateText = (text, maxLength = 100) => {
    if (!text) return '';
    return text.length > maxLength ? text.substring(0, maxLength) + '...' : text;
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
      <div>
        <div className="chat-list-header">
          <h1 className="chat-list-title">Chat Conversations</h1>
        </div>

        <div style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          height: '400px',
          color: 'var(--error)',
          backgroundColor: 'var(--bg-secondary)',
          border: '1px solid var(--border-color)',
          borderRadius: '12px',
          flexDirection: 'column',
          gap: '16px'
        }}>
          <h3>Unable to load chats</h3>
          <p style={{ textAlign: 'center', maxWidth: '400px' }}>
            {error}
          </p>
          <button
            onClick={() => {
              setError('');
              setLoading(true);
              fetchChats();
            }}
            style={{
              background: 'var(--accent-primary)',
              color: 'white',
              border: 'none',
              padding: '12px 24px',
              borderRadius: '8px',
              cursor: 'pointer',
              fontSize: '14px',
              fontWeight: '600'
            }}
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  return (
    <div>
      <div className="chat-list-header">
        <h1 className="chat-list-title">Chat Conversations</h1>

        <div className="chat-filters">
          <div style={{ position: 'relative' }}>
            <Search
              size={16}
              style={{
                position: 'absolute',
                left: '12px',
                top: '50%',
                transform: 'translateY(-50%)',
                color: 'var(--text-muted)'
              }}
            />
            <input
              type="text"
              placeholder="Search chats..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="filter-input"
              style={{ paddingLeft: '40px', width: '300px' }}
            />
          </div>
        </div>
      </div>

      {filteredChats.length === 0 ? (
        <div style={{
          textAlign: 'center',
          padding: '60px 20px',
          color: 'var(--text-secondary)'
        }}>
          <MessageSquare size={48} style={{ marginBottom: '16px', opacity: 0.5 }} />
          <h3 style={{ marginBottom: '8px' }}>
            {searchTerm ? 'No chats found' : 'No chats yet'}
          </h3>
          <p>
            {searchTerm
              ? 'Try adjusting your search terms'
              : 'Chat conversations will appear here when users start chatting'
            }
          </p>
        </div>
      ) : (
        <div className="chat-list">
          {filteredChats.map((chat) => {
            if (!chat || !chat.id) {
              console.warn('Invalid chat object:', chat);
              return null;
            }

            return (
              <Link key={chat.id} to={`${chat.id}`} className="chat-item">
                <div className="chat-header">
                  <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                    <div style={{
                      width: '40px',
                      height: '40px',
                      borderRadius: '50%',
                      backgroundColor: 'var(--accent-primary)',
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                      color: 'white',
                      fontWeight: '600',
                      fontSize: '16px'
                    }}>
                      {chat.userName ? chat.userName.charAt(0).toUpperCase() : '?'}
                    </div>
                    <div>
                      <div className="chat-user">{chat.userName || 'Unknown User'}</div>
                      {chat.userEmail && (
                        <div style={{
                          color: 'var(--text-muted)',
                          fontSize: '14px'
                        }}>
                          {chat.userEmail}
                        </div>
                      )}
                    </div>
                  </div>
                  <div className="chat-date">
                    {formatDate(chat.updatedAt)}
                  </div>
                </div>

                {chat.lastMessage && (
                  <div className="chat-preview">
                    {truncateText(chat.lastMessage)}
                  </div>
                )}

                <div className="chat-meta">
                  <div className="chat-message-count">
                    <MessageSquare size={14} />
                    {chat.messageCount || 0} messages
                  </div>
                  <div style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                    <Calendar size={14} />
                    Started {formatDate(chat.createdAt)}
                  </div>
                </div>
              </Link>
            );
          })}
        </div>
      )}

      {searchTerm && filteredChats.length > 0 && (
        <div style={{
          marginTop: '24px',
          textAlign: 'center',
          color: 'var(--text-muted)',
          fontSize: '14px'
        }}>
          Showing {filteredChats.length} of {chats.length} chats
        </div>
      )}
    </div>
  );
}

export default ChatList;

