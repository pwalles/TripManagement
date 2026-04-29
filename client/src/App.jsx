import React, { useState } from 'react';
import './App.css';
import Register from './components/Register'; 
import Login from './components/Login';
import TeacherDashboard from './components/Dashboard/TeacherDashboard'; 

function App() {
  const [view, setView] = useState('home');
  const [currentUser, setCurrentUser] = useState(null);

  //Teacher Login
  const handleLoginSuccess = (user) => {
    setCurrentUser(user);
    setView('teacherDash');
  };

  //Teacher Logout
  const handleLogout = () => {
    setCurrentUser(null);
    setView('home');
  };
  
  //Go to teacher's page
  if (view === 'teacherDash' && currentUser) {
    return (
      <TeacherDashboard 
        teacher={currentUser} 
        onLogout={handleLogout} 
      />
    );
  }

  /*Returning to the home page and clicking one of the buttons opens
   identical form files, to which the appropriate component has been added for each of them.
   */
  return (
    <div className="home-container">
      {view === 'home' && (
        <>
          <div className="header-top">
            <h1 className="hero-title">מערכת ניהול טיולים</h1>
            <p className="hero-subtitle">בית הספר בנות משה</p>
          </div>

          <div className="actions-container">
            <div className="registration-row">
              <button className="btn-hero btn-blue" onClick={() => setView('studentReg')}>
                רישום תלמידה
              </button>
              <button className="btn-hero btn-blue" onClick={() => setView('teacherReg')}>
                רישום מורה 
              </button>
            </div>

            <div className="login-row">
              <button className="btn-hero btn-login" onClick={() => setView('login')}>
                כניסת מורה רשום
              </button>
            </div>
          </div>
        </>
      )}

      {['studentReg', 'teacherReg', 'login'].includes(view) && (
        <div className="overlay-card">

          {(view === 'studentReg' || view === 'teacherReg') && (
            <Register 
              type={view === 'teacherReg' ? 'teacher' : 'student'} 
              onFinished={() => setView('home')} 
            />
          )}
          
          {view === 'login' && (
            <Login onLoginSuccess={handleLoginSuccess} />
          )}
          
          <div style={{ marginTop: '20px' }}>
            <button className="btn-back" onClick={() => setView('home')}>
              חזרה לדף הבית
            </button>
          </div>
        </div>
      )}
    </div>
  );
}

export default App;