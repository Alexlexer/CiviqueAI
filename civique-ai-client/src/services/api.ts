import axios from 'axios';

const API_URL = 'http://localhost:5096/api/Exam';

export interface QuestionResponse {
    questionText: string;
    topic: string;
}

export interface EvaluationResponse {
    isCorrect: boolean;
    feedback: string;
    improvedAnswer: string;
}

export const api = {
    generateQuestion: async (topic?: string): Promise<QuestionResponse> => {
        const response = await axios.post<QuestionResponse>(`${API_URL}/generate-question`, { topic });
        return response.data;
    },

    evaluateAnswer: async (question: string, answer: string): Promise<EvaluationResponse> => {
        const response = await axios.post<EvaluationResponse>(`${API_URL}/evaluate`, { question, answer });
        return response.data;
    }
};
