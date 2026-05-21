import { BASE_URL, getAuthHeader } from './api';

// backend: GET api/Reports/habit-absences
export const reportService = {
  getHabitAbsences: async () => {
    const response = await fetch(`${BASE_URL}/Reports/habit-absences`, {
      method: 'GET',
      headers: getAuthHeader()
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    return response.json();
  },

  // backend: GET api/Reports/habit-statistics
  getHabitStatistics: async () => {
    const response = await fetch(`${BASE_URL}/Reports/habit-statistics`, {
      method: 'GET',
      headers: getAuthHeader()
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    return response.json();
  },

  // backend: GET api/Reports/goal-statistics
  getGoalStatistics: async () => {
    const response = await fetch(`${BASE_URL}/Reports/goal-statistics`, {
      method: 'GET',
      headers: getAuthHeader()
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    return response.json();
  }
};
