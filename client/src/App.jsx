import React, { useState, useEffect } from 'react'
import { studentService } from './Services/studentService';
import { gradeService } from './Services/gradeService';
import TeacherRegister from './components/Register/TeacherRegister';
import StudentRegister from './components/Register/StudentRegister'; 


function App(){
  return(
  <div>
      <StudentRegister onFinished={() => console.log('Finished!')} />
  </div>
  );
}

export default App;