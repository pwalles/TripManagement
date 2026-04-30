import { BASE_URL, handleResponse } from "./apiUtils";
const LOCATION_URL = `${BASE_URL}/location`; 

//Updating a server location
export const locationService = {
    UpdateLocation: async (locationData) => {
        const response = await fetch(`${LOCATION_URL}/update`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(locationData),
        });
        return handleResponse(response, "failed to update location");
    }
};