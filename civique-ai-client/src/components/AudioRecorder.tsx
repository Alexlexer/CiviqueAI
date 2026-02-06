import React, { useState, useEffect, useRef } from 'react';
import { Mic, Square, Loader2 } from 'lucide-react';

interface AudioRecorderProps {
    onTranscriptionComplete: (text: string) => void;
    isProcessing?: boolean;
}

export const AudioRecorder: React.FC<AudioRecorderProps> = ({ onTranscriptionComplete, isProcessing }) => {
    const [isRecording, setIsRecording] = useState(false);
    const recognitionRef = useRef<any>(null);

    useEffect(() => {
        if ('webkitSpeechRecognition' in window || 'SpeechRecognition' in window) {
            const SpeechRecognition = (window as any).SpeechRecognition || (window as any).webkitSpeechRecognition;
            recognitionRef.current = new SpeechRecognition();
            recognitionRef.current.continuous = false; // Stop after one sentence/pause
            recognitionRef.current.lang = 'fr-FR';
            recognitionRef.current.interimResults = false;

            recognitionRef.current.onresult = (event: any) => {
                const transcript = event.results[0][0].transcript;
                onTranscriptionComplete(transcript);
                setIsRecording(false);
            };

            recognitionRef.current.onerror = (event: any) => {
                console.error('Speech recognition error', event.error);
                setIsRecording(false);
            };

            recognitionRef.current.onend = () => {
                setIsRecording(false);
            };
        } else {
            alert("Votre navigateur ne supporte pas la reconnaissance vocale.");
        }
    }, [onTranscriptionComplete]);

    const toggleRecording = () => {
        if (isRecording) {
            recognitionRef.current?.stop();
        } else {
            try {
                recognitionRef.current?.start();
                setIsRecording(true);
            } catch (e) {
                console.error(e);
            }
        }
    };

    return (
        <div className="flex flex-col items-center">
            <button
                onClick={toggleRecording}
                disabled={isProcessing}
                className={`p-6 rounded-full transition-all shadow-lg ${isRecording
                        ? 'bg-republic-red animate-pulse'
                        : 'bg-republic-blue hover:bg-blue-700'
                    } text-white disabled:opacity-50 disabled:cursor-not-allowed`}
            >
                {isProcessing ? (
                    <Loader2 className="w-8 h-8 animate-spin" />
                ) : isRecording ? (
                    <Square className="w-8 h-8" />
                ) : (
                    <Mic className="w-8 h-8" />
                )}
            </button>
            <p className="mt-4 text-slate-600 font-medium">
                {isRecording ? "Écoute en cours..." : "Appuyez pour répondre"}
            </p>
        </div>
    );
};
