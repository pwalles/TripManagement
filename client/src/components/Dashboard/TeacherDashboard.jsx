import React, { useState } from 'react';
import StudentList from './StudentList';
import TripTeachersList from './TeachersList';
import './TeacherDashboard.css';

/*Display of the teacher's details and a table of her students, 
  there is the option to log out or click a button that will show the additional teachers
*/
const TeacherDashboard = ({ teacher, onLogout }) => {
    const [activeView, setActiveView] = useState('students'); 

    return (
        <div className="dashboard-wrapper">
            <header className="dashboard-header">
                <div className="header-right-group">
                    <h1 className="main-title">ניהול טיולים - בנות משה</h1>
                    <div className="teacher-info-line">
                        <span>שלום, המורה <strong>{teacher.firstName}</strong>{" "}
                            <strong>{teacher.lastName}</strong>{", "}
                            <strong>{teacher.identityNumber}</strong>
                        </span>
                        <span className="info-separator">|</span>
                        <span>כיתה: <strong>ו'{teacher.gradeId}</strong></span>
                    </div>
                </div>
                <div className="header-actions">
                    <button 
                        className={`btn-nav ${activeView === 'teachers' ? 'active' : ''}`}
                        onClick={() => setActiveView(activeView === 'students' ? 'teachers' : 'students')}
                    >
                        {activeView === 'students' ? 'לרשימת המורות' : 'חזרה לתלמידות'}
                    </button>
                    <button className="btn-logout" onClick={onLogout}>התנתקות</button>
                </div>
            </header>

            <main className="dashboard-main">
                {activeView === 'students' ? (
                    <StudentList teacherId={teacher.id} />
                ) : (
                    <TripTeachersList />
                )}
            </main>
        </div>
    );
};

export default TeacherDashboard;