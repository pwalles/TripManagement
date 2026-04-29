import React, {useState} from 'react'
import { teacherService } from '../../Services/teacherService';

const TeacherRegister = ({onFinished}) => {
    const[formData, setFormData] =useState({
        FirstName: '',
        LastName: '',
        IdentityNumber: '',
        GradeName: ''
    });
    const [status, setStatus] = useState({type: '', message: ''});
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [isShowingMessage, setShowingMessage] = useState(false);

    //Identity number check
    const handleChange = (e) => {
        const {name, value} = e.target;

        if(name === 'IdentityNumber'){
            if(!/^\d*$/.test(value) || value.length > 9) 
                return;
        }

        setFormData(prev => ({...prev, [name]: value}));
    };

    const isValid = formData.IdentityNumber.length === 9;
    const isFormReady = formData.FirstName && formData.LastName && formData.GradeName&&isValid;

    const handleRegister = async () =>{
        setIsSubmitting(true);
        setShowingMessage(false);
        try{
            await teacherService.CreateTeacher(formData);
            setStatus({type: 'success', message: 'Registration was successful'});
            setTimeout(()=>{
                setShowingMessage(false);
                setStatus({type: '', message: ''});
                if(onFinished) onFinished();
            },3000);
        }catch(error){
            setStatus({type: 'error', message: error.message || 'Registration failed'});
            setShowingMessage(true);
            setTimeout(()=>{
                setShowingMessage(false);
            },3000);
        }
        finally{
            setIsSubmitting(false);
        }
    }

    return(
        <div style = {{padding: '20px', display: 'flex', flexDirection: 'column', gap: '10px', maxWidth: '400px'}}>
            <h2>Teacher Registration</h2>
           
            <input name = "FirstName" placeholder = 'Enter your first name'
             onChange = {handleChange} value={formData.FirstName}/>
            <input name = "LastName" placeholder = 'Enter your last name'
             onChange = {handleChange} value={formData.LastName}/>
            
            <div>
                <input name = "IdentityNumber" placeholder = 'Enter your Id (9 digits)'
                onChange = {handleChange} value={formData.IdentityNumber}
                style ={{border: '1px solid', borderColor: formData.IdentityNumber.length>0 && !isValid? 'red': '#ccc',
                    outline: 'none',
                    padding: '8px'
                }}
                />
                {formData.IdentityNumber.length > 0 && !isValid && (
                <p style={{color: 'red', fontSize: '12px', margin: '4px 0'}}>Id must be 9 digits</p>
                )}
            </div>

            <input name = "GradeName" placeholder = 'Enter your grade'
             onChange = {handleChange} value={formData.GradeName}/>

                {isShowingMessage && (
                    <div style={{
                        padding: '10px',
                        borderRadius: '4px',
                        backgroundColor: status.type === 'success' ? '#d4edda' : '#f8d7da',
                        color: status.type === 'success' ? '#155724' : '#721c24',
                    }}>
                        {status.message}
                    </div>
                )}

            <button
                onClick={handleRegister}
                disabled={!isFormReady || isSubmitting}
                style={{
                    backgroundColor: isFormReady ? '#4CAF50' : '#ccc',
                    cursor: isFormReady && !isSubmitting ? 'pointer' : 'not-allowed',
                    color: 'white', padding: '10px',
                    border: 'none', borderRadius: '4px'
                }}
            >
                Register
            </button>
        </div>
    )
}

export default TeacherRegister;