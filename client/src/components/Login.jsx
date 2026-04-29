import React, { useState } from 'react';
import { teacherService } from '../Services/teacherService';
import './form.css';

/*
Teacher login form using an ID number. If a teacher with this ID number does not exist,
 an error will be displayed. 
 */
const Login = ({ onLoginSuccess }) => {
    const [id, setId] = useState('');
    const [error, setError] = useState('');

    //Finding the teacher by identity number
    const handleLogin = async () => {
        try {
            const teacher = await teacherService.GetTeacherByIndentityNumber(id);
            if (teacher) {
                onLoginSuccess(teacher);
            }
        } catch (error) {
            setError('לא נמצאה מורה עם מספר זהות זה');
        }
    };

    return (
        <div className="form-container" style={{ alignItems: 'center' }}>
            <h2 className="form-title">התחברות מורה</h2>
            
            <div className="input-group" style={{ width: '100%', maxWidth: '300px' }}>
                <label>מספר זהות</label>
                <input 
                    type="text"
                    className="form-input" 
                    placeholder='הכנס מספר זהות' 
                    value={id}
                    onChange={(e) => setId(e.target.value)}
                />
                {error && <p className="error-text">{error}</p>}
            </div>
            
            <button 
                onClick={handleLogin} 
                className="btn-submit"
                style={{ width: '100%', maxWidth: '300px' }}
            >
                כניסה למערכת
            </button>
        </div>
    );
};

export default Login;