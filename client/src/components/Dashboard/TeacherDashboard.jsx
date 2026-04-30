import React, { useState, useEffect } from 'react';
import MapView from "../MapView";
import StudentList from './StudentList';
import TripTeachersList from './TeachersList';
import { teacherService } from '../../Services/teacherService';
import { locationService } from '../../Services/locationService'; 
import './TeacherDashboard.css';

//Convert coordinates from decimal format to DMS
const decimalToDMS = (decimal) => {
    const d = Math.floor(decimal);
    const minFloat = (decimal - d) * 60;
    const m = Math.floor(minFloat);
    const s = ((minFloat - m) * 60).toFixed(2); 
    return { 
        Degrees: d.toString(), 
        Minutes: m.toString(), 
        Seconds: s.toString() 
    };
};

const TeacherDashboard = ({ teacher, onLogout }) => {
    const [activeView, setActiveView] = useState('students'); 
    const [studentsList, setStudentsList] = useState([]);

    useEffect(() => {
        if (!teacher || !teacher.identityNumber) return;

        //Loading initial location data
        const loadInitialData = async () => {
            try {
                const initialData = await teacherService.GetStudentsSync(teacher.identityNumber);
                
                //Default location
                const JEWISH_QUARTER_LAT = 31.7750;
                const JEWISH_QUARTER_LNG = 35.2315;

                const formattedInitialData = initialData.map(student => {
                    let currentLat = student.location?.latitude || student.location?.Latitude;
                    let currentLng = student.location?.longitude || student.location?.Longitude;

                    if (!currentLat || !currentLng) {
                        currentLat = JEWISH_QUARTER_LAT + (Math.random() - 0.5) * 0.0002;
                        currentLng = JEWISH_QUARTER_LNG + (Math.random() - 0.5) * 0.0002;
                    }

                    return {
                        ...student,
                        location: { latitude: currentLat, longitude: currentLng, lastUpdate: new Date().toISOString() }
                    };
                });
                setStudentsList(formattedInitialData);
            } catch (err) {
                console.error("שגיאה בטעינת הנתונים הראשונית:", err);
            }
        };

        loadInitialData();
        
        const intervalId = setInterval(() => {
            //Random displacement calculation
            setStudentsList(prevStudents => {
                const nextStudents = prevStudents.map(student => {
                    const currentLat = student.location.latitude;
                    const currentLng = student.location.longitude;

                    //Location boundaries
                    const MIN_LAT = 31.7710;
                    const MAX_LAT = 31.7825;
                    const MIN_LNG = 35.2260;
                    const MAX_LNG = 35.2390;

                    //Calculating the size of the displacement
                    // Calculating the size of the displacement
                    const minMove = 0.00009; 
                    const maxMove = 0.0009; 

                    const latDirection = Math.random() > 0.5 ? 1 : -1;
                    const lngDirection = Math.random() > 0.5 ? 1 : -1;

                    const latDistance = (Math.random() * (maxMove - minMove) + minMove) * latDirection;
                    const lngDistance = (Math.random() * (maxMove - minMove) + minMove) * lngDirection;

                    const nextLatRaw = currentLat + latDistance;
                    const nextLngRaw = currentLng + lngDistance;

                    const nextLat = Math.max(MIN_LAT, Math.min(MAX_LAT, nextLatRaw));
                    const nextLng = Math.max(MIN_LNG, Math.min(MAX_LNG, nextLngRaw));

                    return { 
                        ...student, 
                        location: { latitude: nextLat, longitude: nextLng, lastUpdate: new Date().toISOString() } 
                    };
                });

                console.log(`[${new Date().toLocaleTimeString()}] --- מתחיל סנכרון ושליחה לשרת ---`);

                //send location to server
                nextStudents.forEach(student => {
                    const idNumber = student.identityNumber || student.IdentityNumber;
                    const locationPayload = {
                        ID: idNumber,
                        Coordinates: {
                            Latitude: decimalToDMS(student.location.latitude),
                            Longitude: decimalToDMS(student.location.longitude)
                        },
                        Time: student.location.lastUpdate
                    };
                    
                    console.log(`נשלח עדכון לשרת עבור תלמידה ${idNumber}:`, locationPayload);
                    
                    locationService.UpdateLocation(locationPayload).catch(err => 
                        console.error(`שגיאה בשמירת מיקום לתלמידה ${idNumber}:`, err)
                    );
                });
                
                return nextStudents; 
            });
        }, 60000); 
        
        return () => clearInterval(intervalId);
    }, [teacher]);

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
                <div className="dashboard-grid">
                    <div className="content-side">
                        {activeView === 'students' ? (
                            <StudentList teacherId={teacher.id} onDataLoaded={() => {}} />
                        ) : (
                            <TripTeachersList />
                        )}
                    </div>
        
                    <div className="map-side">
                        <div className="map-card-container">
                            <div className="map-frame">
                                <MapView students={studentsList} />
                            </div>
                        </div>
                    </div>
                </div>
            </main>
        </div>
    );
};

export default TeacherDashboard;