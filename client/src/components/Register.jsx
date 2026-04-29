import React, { useState, useEffect } from 'react';
import './form.css';
import { gradeService } from '../Services/gradeService';
import { studentService } from '../Services/studentService';
import { teacherService } from '../Services/teacherService';

//Performing a registration includes checking that all inputs are correct and receiving a status output
const GenericRegister = ({ type, onFinished }) => {
    const isTeacher = type === 'teacher';
    //The differences between a teacher and a student
    const config = {
        title: isTeacher ? 'רישום מורה ' : 'רישום תלמידה ',
        successMsg: 'הרישום בוצע בהצלחה',
        btnText: 'הרשמה',
        serviceAction: isTeacher ? teacherService.CreateTeacher : studentService.CreateStudent
    };

    const [formData, setFormData] = useState({
        FirstName: '',
        LastName: '',
        IdentityNumber: '',
        GradeId: ''
    });

    const [grades, setGrades] = useState([]);
    const [status, setStatus] = useState({ type: '', message: '' });
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [isShowingMessage, setShowingMessage] = useState(false);

    //Viewing existing classes
    useEffect(() => {
        const fetchGrades = async () => {
            try {
                const data = await gradeService.GetAllGrades();
                setGrades(data);
            } catch (error) {
                console.error('Error fetching grades:', error);
            }
        };
        fetchGrades();
    }, []);

    const handleChange = (e) => {
        const { name, value } = e.target;

        //Checks if the number of digits in an identity number is greater than 9
        if (name === 'IdentityNumber') {
            if (!/^\d*$/.test(value) || value.length > 9) return;
        }

        //Converting a class number from a string to an int
        if (name === 'GradeId') {
            setFormData(prev => ({
                ...prev,
                GradeId: value === "" ? "" : parseInt(value)
            }));
            return;
        }

        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const isValidId = formData.IdentityNumber.length === 9;
    const isFormReady = formData.FirstName && formData.LastName && formData.GradeId && isValidId;

    //Sending the details to the registration function
    const handleRegister = async () => {
        setIsSubmitting(true);
        setShowingMessage(false);

        try {
            await config.serviceAction(formData);
            
            setStatus({ type: 'success', message: config.successMsg });
            setShowingMessage(true);
            
            setTimeout(() => {
                setShowingMessage(false);
                if (onFinished) onFinished();
            }, 3000);

        } catch (error) {
            setStatus({ 
                type: 'error', 
                message: error.message || 'הרישום נכשל. ודאי שכל הפרטים נכונים.' 
            });
            setShowingMessage(true);
            setTimeout(() => setShowingMessage(false), 3000);
        } finally {
            setIsSubmitting(false);
        }
    };

    return (
        <div className="form-container">
            <h2 className="form-title">{config.title}</h2>
            
            <div className="input-group">
                <label>שם פרטי</label>
                <input 
                    name="FirstName" 
                    className="form-input"
                    placeholder='הזיני שם פרטי'
                    onChange={handleChange} 
                    value={formData.FirstName}
                />
            </div>

            <div className="input-group">
                <label>שם משפחה</label>
                <input 
                    name="LastName" 
                    className="form-input"
                    placeholder='הזיני שם משפחה'
                    onChange={handleChange} 
                    value={formData.LastName}
                />
            </div>
            
            <div className="input-group">
                <label>מספר זהות</label>
                <input 
                    name="IdentityNumber" 
                    className={`form-input ${formData.IdentityNumber.length > 0 && !isValidId ? 'input-error' : ''}`}
                    placeholder='9 ספרות'
                    onChange={handleChange} 
                    value={formData.IdentityNumber}
                />
                {formData.IdentityNumber.length > 0 && !isValidId && (
                    <p className="error-text">תעודת זהות חייבת להכיל 9 ספרות</p>
                )}
            </div>

            <div className="input-group">
                <label>{'בחירת כיתה'}</label>
                <select 
                    name="GradeId" 
                    className="form-input"
                    onChange={handleChange}
                    value={formData.GradeId}
                >
                    <option value="">בחרי כיתה מהרשימה...</option>
                    {grades.map(grade => (
                        <option key={grade.Id || grade.id} value={grade.Id || grade.id}>
                            {grade.name || grade.Name}
                        </option>
                    ))}
                </select>
            </div>

            {isShowingMessage && (
                <div className={`status-message ${status.type}`}>
                    {status.message}
                </div>
            )}

            <button
                className="btn-submit"
                onClick={handleRegister}
                disabled={!isFormReady || isSubmitting}
            >
                {isSubmitting ? 'מעבד נתונים...' : config.btnText}
            </button>
        </div>
    );
};

export default GenericRegister;