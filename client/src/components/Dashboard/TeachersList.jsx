import React, { useEffect, useState } from 'react';
import { teacherService } from "../../Services/teacherService";

//The component displays a list of teacher data
const TeachersList = () => {
    const [teachers, setTeachers] = useState([]);
    const [loading, setLoading] = useState(true);
    
    //Retrieving teachers data from the server
    useEffect(() => {
        const loadTeachers = async () => {
            try {
                const data = await teacherService.GetAllTeachers(); 
                setTeachers(data);
            } catch (err) {
                console.error("שגיאה בטעינת מורות:", err);
            } finally {
                setLoading(false);
            }
        };
        loadTeachers();
    }, []);

    return (
        <div className="table-section">
            <div className="info-bar">
                <h3 className="info-title">צוות המורות בטיול</h3>
            </div>
            <div className="table-container">
                <table className="persons-table">
                    <thead>
                        <tr>
                            <th>שם המורה</th>
                            <th>כיתה</th>
                        </tr>
                    </thead>
                    <tbody>
                        {loading ? (
                            <tr><td colSpan="2">טוען צוות...</td></tr>
                        ) : teachers.map(t => (
                            <tr key={t.id}>
                                <td>{t.firstName} {t.lastName}</td>
                                <td>ו'{t.gradeId}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
        </div>
    );
};

export default TeachersList;