using System.Text.Json;
using CiviqueAI.API.Models;
using CiviqueAI.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CiviqueAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamController : ControllerBase
{
    private readonly LLMService _llmService;

    // Updated Persona for stricter, exam-like behavior
    private const string ExaminerPersona = 
        "Tu es un examinateur officiel de la préfecture pour l'entretien d'assimilation (naturalisation française). " +
        "Ton objectif est de vérifier si le candidat connaît les RÉALITÉS de la France (Histoire, Géographie, Valeurs, Institutions). " +
        "Sois direct, sérieux et précis. Pose des questions factuales basées sur le 'Livret du Citoyen'.";

    public ExamController(LLMService llmService)
    {
        _llmService = llmService;
    }

    [HttpPost("generate-question")]
    public async Task<ActionResult<QuestionResponse>> GenerateQuestion([FromBody] QuestionRequest request)
    {
        var topic = string.IsNullOrEmpty(request.Topic) ? "Culture Générale et Valeurs" : request.Topic;
        
        // Context injection to guide the LLM
        var context = "RÔLE : Tu es un examinateur strict de la préfecture française.\n" +
              "OBJECTIF : Tester la culture générale et l'intégration du candidat.\n\n" +
              
              "--- THÈME 1 : LES SYMBOLES ET PRINCIPES RÉPUBLICAINS ---\n" +
              "- Devise : Liberté, Égalité, Fraternité. (Origine : Révolution).\n" +
              "- Drapeau : Bleu et Rouge (Ville de Paris), Blanc (Royauté). Réunis par La Fayette.\n" +
              "- Hymne : La Marseillaise. Écrite par Rouget de Lisle en 1792 (Guerre contre l'Autriche).\n" +
              "- Marianne : Allégorie de la République. Porte le bonnet phrygien (symbole de liberté, esclaves affranchis).\n" +
              "- Fête Nationale : 14 Juillet. Commémore la Prise de la Bastille (1789) et la Fête de la Fédération (1790).\n" +
              "- Le Coq : Symbole sportif et culturel (origine latine Gallus = coq et gaulois).\n" +
              "- Laïcité : Loi de 1905 (Aristide Briand). Séparation des Églises et de l'État. Neutralité de l'État. Liberté de conscience.\n" +
              "- Démocratie : Gouvernement du peuple, par le peuple, pour le peuple.\n\n" +

              "--- THÈME 2 : HISTOIRE DE FRANCE (CHRONOLOGIE) ---\n" +
              "- Antiquité : Les Gaulois (Vercingétorix battu par César à Alésia en -52).\n" +
              "- Moyen Âge : Clovis (1er roi des Francs, baptême), Charlemagne (Empereur 800, école), Louis IX (Saint-Louis), Jeanne d'Arc (Guerre de Cent Ans).\n" +
              "- Renaissance : François 1er (Chambord, Léonard de Vinci), Henri IV (Édit de Nantes 1598 - tolérance religieuse).\n" +
              "- Monarchie Absolue : Louis XIV (Roi Soleil, Versailles).\n" +
              "- Révolution (1789) : Fin de la monarchie absolue, Déclaration des Droits de l'Homme et du Citoyen.\n" +
              "- XIXe siècle : Napoléon 1er (Code Civil, Préfets, Lycées), Victor Hugo, Louis Pasteur (Vaccin rage).\n" +
              "- Guerres Mondiales : 1914-1918 (Poilus, Verdun, Clémenceau, Armistice 11 nov). 1939-1945 (De Gaulle, Appel du 18 juin, Résistance, Jean Moulin, Armistice 8 mai).\n" +
              "- Ve République (1958) : Constitution actuelle, Charles de Gaulle 1er président.\n" +
              "- Dates sociales : 1848 (Abolition esclavage - Schoelcher), 1944 (Vote des femmes), 1975 (IVG - Simone Veil), 1981 (Abolition peine de mort - Badinter).\n\n" +

              "--- THÈME 3 : GÉOGRAPHIE ---\n" +
              "- Frontières : Espagne, Andorre, Monaco, Italie, Suisse, Allemagne, Luxembourg, Belgique.\n" +
              "- Fleuves : Seine (Paris), Loire (le plus long), Rhône (hydroélectricité), Garonne, Rhin (frontière).\n" +
              "- Montagnes : Alpes (Mont Blanc 4807m - toit de l'Europe), Pyrénées, Jura, Vosges, Massif Central.\n" +
              "- Grandes Villes : Paris, Marseille, Lyon, Toulouse, Nice, Nantes, Strasbourg, Bordeaux, Lille.\n" +
              "- Outre-Mer (DROM) : Guadeloupe, Martinique (Antilles), Guyane (Amérique Sud), La Réunion, Mayotte (Océan Indien).\n" +
              "- Outre-Mer (COM) : Polynésie, Nouvelle-Calédonie, Saint-Martin...\n\n" +

              "--- THÈME 4 : INSTITUTIONS ET POLITIQUE ---\n" +
              "- Président : Chef de l'État, Chef des armées, élu pour 5 ans (Quinquennat). Palais de l'Élysée.\n" +
              "- Premier Ministre : Chef du Gouvernement, nommé par le Président. Hôtel de Matignon.\n" +
              "- Gouvernement : Ministres nommés par le Président sur proposition du Premier Ministre.\n" +
              "- Parlement (Pouvoir Législatif) : Vote la loi et contrôle le gouvernement. Bicaméral.\n" +
              "   1. Assemblée Nationale : 577 Députés (Palais Bourbon). Élus au suffrage direct.\n" +
              "   2. Sénat : 348 Sénateurs (Palais du Luxembourg). Élus au suffrage indirect.\n" +
              "- Conseil Constitutionnel : Vérifie que les lois respectent la Constitution.\n" +
              "- Maire : Élu par le conseil municipal (6 ans). Officier d'état civil (mariages).\n" +
              "- Préfet : Représentant de l'État dans le département.\n\n" +

              "--- THÈME 5 : L'EUROPE ---\n" +
              "- Siège : Strasbourg (Parlement) et Bruxelles (Commission).\n" +
              "- Symboles : Drapeau (12 étoiles or sur fond bleu), Hymne (Ode à la joie - Beethoven), Monnaie (Euro).\n" +
              "- Pays fondateurs : France, Allemagne, Italie, Belgique, Pays-Bas, Luxembourg.\n\n" +

              "--- THÈME 6 : CULTURE ET ART DE VIVRE ---\n" +
              "- Littérature : Molière, Voltaire, Rousseau, Hugo, Zola, Camus, Sartre.\n" +
              "- Arts : Rodin (Sculpture), Monet (Impressionnisme), Renoir.\n" +
              "- Cinéma : Frères Lumière (Inventeurs), Festival de Cannes (Palme d'Or).\n" +
              "- Gastronomie : Vin (Bordeaux, Bourgogne), Fromages (+400 types), Baguette.\n" +
              "- Sport : Tour de France (Cyclisme), Coupe du monde 1998/2018 (Football).\n\n" +

              "--- THÈME 7 : DROITS ET DEVOIRS ---\n" +
              "- Droits : Sûreté, liberté d'opinion/expression, droit de grève, droit de propriété, droit de vote.\n" +
              "- Devoirs : Respecter la loi, payer l'impôt, cotiser aux charges sociales, participer à la défense (JAPD), être juré d'assises.";

            var prompt = $"Sujet demandé : '{topic}'.\n" +
                        $"Contexte Savant : {context}\n\n" +
                        "INSTRUCTION : Agis comme un agent de préfecture lors de l'entretien de naturalisation.\n" +
                        "TÂCHE : Pose une question précise (Niveau B1/B2) liée au sujet demandé en utilisant le contexte ci-dessus.\n" +
                        "RÈGLES :\n" +
                        "1. Pas de politesses inutiles. Direct à la question.\n" +
                        "2. Varie les formulations (Qui a..., En quelle année..., Citez...).\n" +
                        "3. Si le sujet est 'Motivation', demande pourquoi le candidat veut être français.\n" +
                        "QUESTION (FRANÇAIS) :";

        var questionText = await _llmService.GetCompletionAsync(ExaminerPersona, prompt);

        // CLEANUP: Remove any "Explanation" or "Thinking" blocks that local LLMs might add
        if (questionText.Contains("###"))
        {
            questionText = questionText.Split("###")[0].Trim();
        }
        // Remove common English prefixes if they appear
        questionText = questionText.Replace("Question:", "").Replace("Answer:", "").Trim();

        return Ok(new QuestionResponse(questionText, topic));
    }

    [HttpPost("evaluate")]
    public async Task<ActionResult<EvaluationResponse>> EvaluateAnswer([FromBody] EvaluationRequest request)
    {
        var prompt = 
            $"Question posée : '{request.Question}'\n" +
            $"Réponse du candidat : '{request.Answer}'\n\n" +
            "Tâche : Évalue la réponse du candidat.\n" +
            "RÈGLES STRICTES :\n" +
            "1. Langue : FRANÇAIS UNIQUEMENT. Tout ton feedback doit être en français.\n" +
            "2. Format : JSON valide uniquement.\n" +
            "Format de réponse JSON attendu :\n" +
            "{\n" +
            "  \"isCorrect\": boolean,\n" +
            "  \"feedback\": \"Ton feedback DÉTAILLÉ en FRANÇAIS (explique pourquoi c'est juste ou faux).\",\n" +
            "  \"improvedAnswer\": \"Une suggestion de meilleure réponse en bon FRANÇAIS.\"\n" +
            "}";

        var responseJson = await _llmService.GetCompletionAsync(ExaminerPersona + " Réponds UNIQUEMENT en JSON valide.", prompt);

        try 
        {
            // Simple cleanup for markdown code blocks if the LLM adds them
            responseJson = responseJson.Replace("```json", "").Replace("```", "").Trim();
            
            var result = JsonSerializer.Deserialize<EvaluationResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return Ok(result);
        }
        catch
        {
            // Fallback if JSON parsing fails (common with smaller local models)
            return Ok(new EvaluationResponse(false, "Erreur d'analyse de la réponse IA. " + responseJson, "N/A"));
        }
    }
}
