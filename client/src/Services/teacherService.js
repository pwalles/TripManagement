const BASE_URL = "http://localhost:5010/api";
const TEACHER_URL = `${BASE_URL}/teacher`;

/*The teacherService includes methods to fetch all teachers, fetch a specific teacher by ID,
 fetch students associated with a teacher, and create a new teacher.
  Each method handles API responses and errors appropriately.
*/

export const teacherService = {
    //Returns all teachers
    GetAllTeachers: async () => {
        const response = await fetch(TEACHER_URL);
        return handleResponse(response, "failed to fetch all teachers");
    },

    //Returns a specific teacher by ID
    GetTeacher: async (id) => {
        const response = await fetch(`${TEACHER_URL}/${id}`);
        return handleResponse(response, `failed to fetch teacher with id ${id}`);
    },

    //Returns students associated with a specific teacher
    GetStudentsByTeacher: async (teacherId) => {
        const response = await fetch(`${TEACHER_URL}/${teacherId}/students`);
        return handleResponse(response, `failed to fetch students`);
    },

    //Creates a new teacher
    CreateTeacher: async (teacherData) => {
        const response = await fetch(TEACHER_URL, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(teacherData),
        });
        return handleResponse(response, "failed to create teacher");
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