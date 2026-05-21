const BASE_URL = "http://localhost:5294/api";

const getAuthHeader = () => ({
    'Authorization': `Bearer ${localStorage.getItem("token")}`,
    'Content-Type': 'application/json'
});

export { BASE_URL, getAuthHeader };
