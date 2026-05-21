import { BASE_URL, getAuthHeader } from './api';

export const habitService = {
    // backend: GET api/Categories
    getCategories: () =>
        fetch(`${BASE_URL}/Categories`, { headers: getAuthHeader() })
            .then(res => res.json()),

    // backend: POST api/Habits
    createHabit: (data) =>
        fetch(`${BASE_URL}/Habits`, {
            method: 'POST',
            headers: getAuthHeader(),
            body: JSON.stringify(data)
        }).then(res => res.json()),

    // backend: GET api/Habits/completed
    getCompletedHabits: () =>
        fetch(`${BASE_URL}/Habits/completed`, { headers: getAuthHeader() })
            .then(res => res.json()),

    // backend: GET api/Habits/active
    getActiveHabits: () =>
        fetch(`${BASE_URL}/Habits/active`, { headers: getAuthHeader() })
            .then(res => res.json()),

    // backend: GET api/Habits/{id}
    getHabitById: (id) =>
        fetch(`${BASE_URL}/Habits/${id}`, { headers: getAuthHeader() })
            .then(res => res.json()),

    // backend: PUT api/Habits
    updateHabit: (data) =>
        fetch(`${BASE_URL}/Habits`, {
            method: 'PUT',
            headers: getAuthHeader(),
            body: JSON.stringify(data)
        }).then(res => res.json()),

    // backend: DELETE api/Habits/{id}
    deleteHabit: (id) =>
        fetch(`${BASE_URL}/Habits/${id}`, {
            method: 'DELETE',
            headers: getAuthHeader()
        }).then(res => res.json()),

    // backend: PUT api/Habits/{id}/complete
    completeHabit: (id) =>
        fetch(`${BASE_URL}/Habits/${id}/complete`, {
            method: 'PUT',
            headers: getAuthHeader()
        }).then(res => res.json()),

    // backend: POST api/HabitTrackings
    addProgress: (data) =>
        fetch(`${BASE_URL}/HabitTrackings`, {
            method: 'POST',
            headers: getAuthHeader(),
            body: JSON.stringify(data)  // { habitId, value } bekler
        }).then(res => res.json()),

    // backend: DELETE api/HabitTrackings/undo/{habitId}
    removeProgress: (habitId) =>
        fetch(`${BASE_URL}/HabitTrackings/undo/${habitId}`, {
            method: 'DELETE',
            headers: getAuthHeader()
        }).then(res => res.json()),

    // backend: GET api/HabitTrackings/history?habitId=&startDate=&endDate=
    getTrackingHistory: (habitId, startDate, endDate) => {
        let url = `${BASE_URL}/HabitTrackings/history?habitId=${habitId}`;
        if (startDate) url += `&startDate=${startDate}`;
        if (endDate) url += `&endDate=${endDate}`;
        return fetch(url, { headers: getAuthHeader() }).then(res => res.json());
    },

    // backend: POST api/Habits/check-expired
    checkExpiredHabits: () =>
        fetch(`${BASE_URL}/Habits/check-expired`, {
            method: 'POST',
            headers: getAuthHeader()
        }).then(res => res.json()),

    // backend: GET api/Habits/archived
    getArchivedHabits: () =>
        fetch(`${BASE_URL}/Habits/archived`, { headers: getAuthHeader() })
            .then(res => res.json()),

    // backend: PUT api/Habits/{id}/archive
    archiveHabit: (id) =>
        fetch(`${BASE_URL}/Habits/${id}/archive`, {
            method: 'PUT',
            headers: getAuthHeader()
        }).then(res => res.json()),

    // backend: PUT api/Habits/{id}/unarchive
    unarchiveHabit: (id) =>
        fetch(`${BASE_URL}/Habits/${id}/unarchive`, {
            method: 'PUT',
            headers: getAuthHeader()
        }).then(res => res.json())
};