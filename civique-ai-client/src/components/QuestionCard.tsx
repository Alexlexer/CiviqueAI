import React from 'react';

interface QuestionCardProps {
    question: string;
    topic: string;
}

export const QuestionCard: React.FC<QuestionCardProps> = ({ question, topic }) => {
    return (
        <div className="bg-white rounded-2xl shadow-xl p-8 max-w-2xl w-full mx-auto transform transition-all animate-fade-in hover:shadow-2xl border-l-8 border-republic-blue">
            <div className="flex items-center space-x-2 mb-4">
                <span className="px-3 py-1 bg-blue-100 text-republic-blue rounded-full text-xs font-bold uppercase tracking-wider">
                    {topic}
                </span>
            </div>
            <h2 className="text-3xl font-bold text-slate-800 leading-tight">
                {question}
            </h2>
            <div className="mt-6 flex items-center justify-end">
                <div className="h-1 w-20 bg-gradient-to-r from-republic-blue via-white to-republic-red rounded-full"></div>
            </div>
        </div>
    );
};
