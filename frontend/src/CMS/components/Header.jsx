import React from 'react';
import { LogOut, User } from 'lucide-react';

function Header({ admin, onLogout }) {
  return (
    <div className="cms-header">
      <div className="header-left">
        <h1 className="header-title">Therapist Chat CMS</h1>
      </div>
      
      <div className="header-right">
        <div className="admin-info">
          <User size={16} />
          <span>{admin?.username || 'Admin'}</span>
        </div>
        
        <button onClick={onLogout} className="logout-btn">
          <LogOut size={16} />
          Logout
        </button>
      </div>
    </div>
  );
}

export default Header;




