import React, { useState, useEffect } from 'react';
import {
  MessageSquare,
  Users,
  Activity,
  TrendingUp,
  Clock,
  BarChart3
} from 'lucide-react';

const API_BASE_URL = 'https://psychoapi.codingelephants.com/api';

function Dashboard() {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchStats();
  }, []);

  const fetchStats = async () => {
    try {
      const token = localStorage.getItem('adminToken');
      const response = await fetch(`${API_BASE_URL}/admin/stats`, {
        headers: {
          'Authorization': `Bearer ${token}`
        }
      });

      if (response.ok) {
        const data = await response.json();
        setStats(data);
      } else {
        const errorText = await response.text();
        setError(`Failed to load statistics: ${response.status} ${errorText}`);
      }
    } catch (err) {
      setError(`Network error: ${err.message}`);
    } finally {
      setLoading(false);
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
      <div>
        <div style={{ marginBottom: '32px' }}>
          <h1 style={{
            fontSize: '32px',
            fontWeight: '700',
            color: 'var(--text-primary)',
            marginBottom: '8px'
          }}>
            Dashboard
          </h1>
          <p style={{
            color: 'var(--text-secondary)',
            fontSize: '16px'
          }}>
            Overview of your therapist chat system
          </p>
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
          <h3>Unable to load dashboard data</h3>
          <p style={{ textAlign: 'center', maxWidth: '400px' }}>
            {error}
          </p>
          <button
            onClick={() => {
              setError('');
              setLoading(true);
              fetchStats();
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

  const statCards = [
    {
      title: 'Total Chats',
      value: stats?.totalChats || 0,
      icon: MessageSquare,
      color: 'var(--accent-primary)'
    },
    {
      title: 'Total Messages',
      value: stats?.totalMessages || 0,
      icon: Activity,
      color: 'var(--accent-secondary)'
    },
    {
      title: 'Unique Users',
      value: stats?.uniqueUsers || 0,
      icon: Users,
      color: 'var(--success)'
    },
    {
      title: 'Today\'s Chats',
      value: stats?.todayChats || 0,
      icon: Clock,
      color: 'var(--warning)'
    }
  ];

  return (
    <div>
      <div style={{ marginBottom: '32px' }}>
        <h1 style={{
          fontSize: '32px',
          fontWeight: '700',
          color: 'var(--text-primary)',
          marginBottom: '8px'
        }}>
          Dashboard
        </h1>
        <p style={{
          color: 'var(--text-secondary)',
          fontSize: '16px'
        }}>
          Overview of your therapist chat system
        </p>
      </div>

      <div className="dashboard-grid">
        {statCards.map((stat, index) => {
          const Icon = stat.icon;
          return (
            <div key={index} className="stat-card">
              <div className="stat-header">
                <span className="stat-title">{stat.title}</span>
                <Icon className="stat-icon" style={{ color: stat.color }} />
              </div>
              <div className="stat-value">{stat.value.toLocaleString()}</div>
              {stat.title === 'Total Chats' && stats?.averageMessagesPerChat && (
                <div className="stat-change">
                  Avg. {stats.averageMessagesPerChat} messages per chat
                </div>
              )}
            </div>
          );
        })}
      </div>

      <div style={{
        marginTop: '32px',
        padding: '24px',
        backgroundColor: 'var(--bg-secondary)',
        border: '1px solid var(--border-color)',
        borderRadius: '12px'
      }}>
        <h2 style={{
          fontSize: '20px',
          fontWeight: '600',
          color: 'var(--text-primary)',
          marginBottom: '16px',
          display: 'flex',
          alignItems: 'center',
          gap: '8px'
        }}>
          <BarChart3 size={20} />
          System Overview
        </h2>

        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          gap: '16px'
        }}>
          <div>
            <div style={{ color: 'var(--text-secondary)', fontSize: '14px', marginBottom: '4px' }}>
              Average Messages per Chat
            </div>
            <div style={{ color: 'var(--text-primary)', fontSize: '18px', fontWeight: '600' }}>
              {stats?.averageMessagesPerChat || 0}
            </div>
          </div>

          <div>
            <div style={{ color: 'var(--text-secondary)', fontSize: '14px', marginBottom: '4px' }}>
              System Status
            </div>
            <div style={{
              color: 'var(--success)',
              fontSize: '18px',
              fontWeight: '600',
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <div style={{
                width: '8px',
                height: '8px',
                backgroundColor: 'var(--success)',
                borderRadius: '50%'
              }}></div>
              Online
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;

