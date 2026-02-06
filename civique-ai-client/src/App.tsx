import { useState } from 'react';
import { api } from './services/api';
import type { QuestionResponse, EvaluationResponse } from './services/api';
import { AudioRecorder } from './components/AudioRecorder';
import { QuestionCard } from './components/QuestionCard';
import { BookOpen, CheckCircle, XCircle, ArrowRight, RefreshCw } from 'lucide-react';

function App() {
  console.log("App component mounting...");
  const [gameState, setGameState] = useState<'idle' | 'loading' | 'question_ready' | 'evaluating' | 'feedback_ready'>('idle');
  const [currentQuestion, setCurrentQuestion] = useState<QuestionResponse | null>(null);
  const [evaluation, setEvaluation] = useState<EvaluationResponse | null>(null);
  const [userAnswer, setUserAnswer] = useState<string>('');

  const startExam = async () => {
    setGameState('loading');
    try {
      const q = await api.generateQuestion("Culture Générale et Valeurs");
      setCurrentQuestion(q);
      setGameState('question_ready');
      setEvaluation(null);
      setUserAnswer('');
    } catch (e) {
      console.error(e);
      alert("Erreur de connexion au serveur (Vérifiez que l'API .NET et LM Studio tournent)");
      setGameState('idle');
    }
  };

  const handleTranscription = async (text: string) => {
    if (!text) return;
    setUserAnswer(text);
    setGameState('evaluating');

    if (!currentQuestion) return;

    try {
      const result = await api.evaluateAnswer(currentQuestion.questionText, text);
      setEvaluation(result);
      setGameState('feedback_ready');
    } catch (e) {
      console.error(e);
      alert("Erreur lors de l'évaluation");
      setGameState('question_ready');
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-blue-50 flex flex-col items-center justify-center p-4">
      {/* Header */}
      <header className="absolute top-0 w-full p-6 flex justify-between items-center text-republic-blue">
        <div className="flex items-center gap-2 font-bold text-xl">
          <BookOpen className="w-8 h-8" />
          <span>CiviqueAI</span>
        </div>
        <div className="flex gap-2">
          <div className="w-4 h-4 rounded-full bg-republic-blue"></div>
          <div className="w-4 h-4 rounded-full bg-republic-white border border-slate-200"></div>
          <div className="w-4 h-4 rounded-full bg-republic-red"></div>
        </div>
      </header>

      {/* Main Content */}
      <main className="w-full max-w-4xl flex flex-col items-center gap-8">

        {gameState === 'idle' && (
          <div className="text-center space-y-6 animate-fade-in-up">
            <h1 className="text-6xl font-extrabold text-slate-900 tracking-tight">
              Préparez votre <br />
              <span className="text-transparent bg-clip-text bg-gradient-to-r from-republic-blue to-republic-red">
                Entretien
              </span>
            </h1>
            <p className="text-xl text-slate-600 max-w-lg mx-auto">
              L'intelligence artificielle pour s'entraîner aux questions de l'examen civique français.
            </p>
            <button
              onClick={startExam}
              className="px-8 py-4 bg-republic-blue text-white rounded-full font-bold text-lg hover:bg-blue-700 transition-all shadow-xl hover:shadow-2xl transform hover:-translate-y-1"
            >
              Commencer l'Entraînement
            </button>
          </div>
        )}

        {gameState === 'loading' && (
          <div className="flex flex-col items-center animate-pulse">
            <RefreshCw className="w-12 h-12 text-republic-blue animate-spin mb-4" />
            <p className="text-lg font-medium text-slate-500">Génération de la question avec l'IA...</p>
          </div>
        )}

        {(gameState === 'question_ready' || gameState === 'evaluating' || gameState === 'feedback_ready') && currentQuestion && (
          <div className="w-full flex flex-col items-center gap-8">
            <QuestionCard question={currentQuestion.questionText} topic={currentQuestion.topic} />

            {/* Answer Section */}
            {gameState !== 'feedback_ready' && (
              <div className="flex flex-col items-center gap-4 w-full">
                <AudioRecorder
                  onTranscriptionComplete={handleTranscription}
                  isProcessing={gameState === 'evaluating'}
                />

                <div className="flex items-center w-full max-w-lg gap-4 my-4">
                  <div className="h-px bg-slate-300 flex-1"></div>
                  <span className="text-slate-400 font-medium">OU ÉCRIRE</span>
                  <div className="h-px bg-slate-300 flex-1"></div>
                </div>

                <div className="flex w-full max-w-lg gap-2">
                  <input
                    type="text"
                    placeholder="Votre réponse ici..."
                    className="flex-1 p-4 rounded-xl border border-slate-300 shadow-sm focus:ring-2 focus:ring-republic-blue focus:border-transparent outline-none transition-all"
                    onKeyDown={(e) => {
                      if (e.key === 'Enter' && e.currentTarget.value.trim()) {
                        handleTranscription(e.currentTarget.value);
                        e.currentTarget.value = '';
                      }
                    }}
                  />
                  <button
                    className="bg-republic-blue text-white p-4 rounded-xl hover:bg-blue-700 transition-colors shadow-md disabled:opacity-50"
                    onClick={(e) => {
                      const input = e.currentTarget.previousElementSibling as HTMLInputElement;
                      if (input.value.trim()) {
                        handleTranscription(input.value);
                        input.value = '';
                      }
                    }}
                    disabled={gameState === 'evaluating'}
                  >
                    <ArrowRight className="w-6 h-6" />
                  </button>
                </div>

                {userAnswer && (
                  <div className="text-slate-500 italic mt-2">"{userAnswer}"</div>
                )}
              </div>
            )}
          </div>
        )}
        {gameState === 'feedback_ready' && evaluation && (
          <div className="w-full max-w-2xl bg-white rounded-2xl shadow-xl p-8 border border-slate-100 animate-fade-in-up">
            <div className="flex items-center gap-4 mb-6">
              {evaluation.isCorrect ? (
                <CheckCircle className="w-12 h-12 text-green-500" />
              ) : (
                <XCircle className="w-12 h-12 text-republic-red" />
              )}
              <h3 className="text-2xl font-bold text-slate-800">
                {evaluation.isCorrect ? "Excellent !" : "À améliorer"}
              </h3>
            </div>

            <div className="space-y-4">
              <div className="bg-slate-50 p-4 rounded-lg">
                <p className="font-semibold text-slate-700 mb-2">Feedback de l'Examinateur :</p>
                <p className="text-slate-600">{evaluation.feedback}</p>
              </div>

              <div className="bg-blue-50 p-4 rounded-lg">
                <p className="font-semibold text-republic-blue mb-2">Suggestion de réponse :</p>
                <p className="text-slate-800 italic">{evaluation.improvedAnswer}</p>
              </div>

              <div className="bg-gray-50 p-4 rounded-lg">
                <p className="font-semibold text-gray-700 mb-2">Votre réponse :</p>
                <p className="text-gray-600 italic">"{userAnswer}"</p>
              </div>
            </div>

            <button
              onClick={startExam}
              className="mt-8 w-full py-4 bg-slate-900 text-white rounded-xl font-bold hover:bg-slate-800 transition-colors flex items-center justify-center gap-2"
            >
              Question Suivante <ArrowRight className="w-5 h-5" />
            </button>
          </div>
        )}

      </main>
    </div>
  );
}

export default App;
