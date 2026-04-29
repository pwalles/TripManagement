import { BASE_URL, handleResponse } from "./apiUtils";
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