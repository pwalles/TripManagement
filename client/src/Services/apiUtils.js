export const BASE_URL = "http://localhost:5010/api";

export async function handleResponse(response, errorMessage) {
    //Error
    if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.message || errorMessage);
    }

    //Empty respone
    const text = await response.text();
    if (!text) {
        return null; 
    }

    return JSON.parse(text); 
}