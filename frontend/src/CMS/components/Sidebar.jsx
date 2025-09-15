import React from 'react';
import { Link, useLocation } from 'react-router-dom';
import {
  LayoutDashboard,
  MessageSquare,
  BarChart3,
  Settings,
  Users,
  Activity
} from 'lucide-react';

function Sidebar() {
  const location = useLocation();

  const navItems = [
    {
      path: 'dashboard',
      label: 'Dashboard',
      icon: LayoutDashboard
    },
    {
      path: 'chats',
      label: 'Chats',
      icon: MessageSquare
    }
  ];

  return (
    <div className="cms-sidebar">
      <div className="sidebar-header">
        <Link to="/" className="sidebar-logo">
          Therapist Chat CMS
        </Link>
      </div>

      <nav className="sidebar-nav">
        {navItems.map((item) => {
          const Icon = item.icon;
          const isActive = location.pathname.endsWith(item.path) ||
            (item.path === 'chats' && location.pathname.includes('/chats'));

          return (
            <Link
              key={item.path}
              to={item.path}
              className={`nav-item ${isActive ? 'active' : ''}`}
            >
              <Icon className="nav-icon" />
              {item.label}
            </Link>
          );
        })}
      </nav>
    </div>
  );
}

export default Sidebar;

