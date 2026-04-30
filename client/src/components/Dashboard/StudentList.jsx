import React, { useEffect, useState } from 'react';
import { teacherService } from "../../Services/teacherService";

//The component displays a list of student data in the teacher's class.
const StudentList = ({ teacherId, onDataLoaded }) => {
    const [students, setStudents] = useState([]);
    const [loading, setLoading] = useState(true);

    //Retrieving students data from the server
    useEffect(() => {
        const loadStudents = async () => {
            try {
                const data = await teacherService.GetStudentsByTeacher(teacherId);
                setStudents(data);

                if (onDataLoaded) 
                    onDataLoaded(data);
            } catch (err) {
                console.error("שגיאה בטעינת תלמידות:", err);
            } finally {
                setLoading(false);
            }
        };
        if (teacherId) loadStudents();
    }, [teacherId, onDataLoaded]);

    return (
        <div className="table-section">
            <div className="info-bar">
                <h3 className="info-title">רשימת תלמידות הכיתה</h3>
                <div className="student-count">
                    סה"כ תלמידות רשומות: <strong>{students.length}</strong>
                </div>
            </div>
            <div className="table-container">
                <table className="persons-table">
                    <thead>
                        <tr>
                            <th>מספר זהות</th>
                            <th>שם פרטי</th>
                            <th>שם משפחה</th>
                        </tr>
                    </thead>
                    <tbody>
                        {loading ? (
                            <tr><td colSpan="3" className="loading-message">טוען נתונים...</td></tr>
                        ) : students.length > 0 ? (
                            students.map(s => (
                                <tr key={s.identityNumber}>
                                    <td>{s.identityNumber}</td>
                                    <td>{s.firstName}</td>
                                    <td>{s.lastName}</td>
                                </tr>
                            ))
                        ) : (
                            <tr><td colSpan="3" className="empty-table-message">אין תלמידות רשומות.</td></tr>
                        )}
                    </tbody>
                </table>
            </div>
        </div>
    );
};

export default StudentList;