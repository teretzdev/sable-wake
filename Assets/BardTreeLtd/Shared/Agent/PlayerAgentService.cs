using BardTreeLtd.Shared.Pause;
using UnityEngine;

namespace BardTreeLtd.Shared.Agent
{
    public class PlayerAgentService : MonoBehaviour, IAgentService, IBlackboardValueOwner
    {
        public const string AgentId = "player";

        [Tooltip("The name subtitles and speech show for the player. Leave empty to use the GameObject's name.")]
        [SerializeField] string displayName = string.Empty;

        [SerializeField] BlackboardValueTemplate[] blackboardValueTemplates = new BlackboardValueTemplate[0];
        [SerializeField] BlackboardValue[] blackboardValues = new BlackboardValue[0];

        readonly IBlackboardService blackboardService = new BlackboardService();
        readonly PauseService pauseService = new PauseService();

        void Start()
        {
            ApplyBlackboardValues();
            AgentLifecycle.NotifyAgentStarted(this);
        }

        public IPauseService GetPauseService() => pauseService;

        public IBlackboardService GetBlackboardService() => blackboardService;

        public string GetID() => AgentId;

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public string GetDisplayName() => string.IsNullOrEmpty(displayName) ? null : displayName;

        public BlackboardValue[] GetBlackboardValues()
        {
            blackboardValues ??= new BlackboardValue[0];
            return blackboardValues;
        }

        public void SetBlackboardValues(BlackboardValue[] values)
        {
            blackboardValues = values ?? new BlackboardValue[0];
            ApplyBlackboardValues();
        }

        public BlackboardValueTemplate[] GetBlackboardValueTemplates()
        {
            blackboardValueTemplates ??= System.Array.Empty<BlackboardValueTemplate>();
            return blackboardValueTemplates;
        }

        public void SetBlackboardValueTemplates(BlackboardValueTemplate[] templates)
        {
            blackboardValueTemplates = templates ?? System.Array.Empty<BlackboardValueTemplate>();
            ApplyBlackboardValues();
        }

        void ApplyBlackboardValues()
        {
            if (blackboardValueTemplates != null)
            {
                for (var i = 0; i < blackboardValueTemplates.Length; i++)
                {
                    var template = blackboardValueTemplates[i];
                    if (template == null) continue;
                    var values = template.GetValues();
                    for (var j = 0; j < values.Length; j++)
                        values[j]?.Apply(blackboardService);
                }
            }

            if (blackboardValues != null)
            {
                for (var i = 0; i < blackboardValues.Length; i++)
                    blackboardValues[i]?.Apply(blackboardService);
            }
        }
    }
}
