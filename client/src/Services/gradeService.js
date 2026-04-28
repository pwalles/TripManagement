const BASE_URL = "http://localhost:5010/api";
const GRADE_URL = `${BASE_URL}/grade`;

//The gradeService includes methods to fetch all grades and fetch a specific grade by ID.
export const gradeService = {
    //Returns all grades
    GetAllGrades: async () => {
        const response = await fetch(GRADE_URL);
        return handleResponse(response, "failed to fetch all grades");
    },

    //Returns a specific grade by ID
    GetGradeById: async (id) => {
        const response = await fetch(`${GRADE_URL}/${id}`);
        return handleResponse(response, `failed to fetch grade with id ${id}`);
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