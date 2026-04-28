const BASE_URL = "http://localhost:5010/api";
const STUDENT_URL = `${BASE_URL}/student`;

/*The studentService includes methods to fetch all students,
 fetch a specific student by ID, and create a new student.
*/
export const studentService = {
    //Returns all students
    GetAllStudents: async () => {
        const response = await fetch(STUDENT_URL);
        return handleResponse(response, "failed to fetch all students");
    },

    //Returns a specific student by ID
    GetStudentById: async (id) => {
        const response = await fetch(`${STUDENT_URL}/${id}`);
        return handleResponse(response, `failed to fetch student with id ${id}`);
    },

    //Creates a new student
    CreateStudent: async (studentData) => {
        const response = await fetch(STUDENT_URL, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(studentData),
        });
        return handleResponse(response, "failed to create student");
    }
};

//Handles API responses and errors
async function handleResponse(response, errorMessage) {
    if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.message || errorMessage);
    }

    return await response.json();
}