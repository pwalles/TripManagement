export const BASE_URL = "http://localhost:5010/api";

//Handles API responses and errors
export async function handleResponse(response, errorMessage) {
    if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.message || errorMessage);
    }

    return await response.json();
}