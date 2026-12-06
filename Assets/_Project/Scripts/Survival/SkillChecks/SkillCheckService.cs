using System;
using System.Collections.Generic;
using Furtardew.Core;

namespace Furtardew.Survival
{
    /// <summary>
    /// Gathers modifiers from all registered sources, rolls, and broadcasts the result.
    /// Gameplay code never rolls dice directly; it always goes through here so the UI sees every check.
    /// </summary>
    public sealed class SkillCheckService
    {
        private readonly IRandomSource _random;
        private readonly List<ISkillModifierSource> _sources = new List<ISkillModifierSource>();
        private readonly List<SkillModifier> _buffer = new List<SkillModifier>();

        public SkillCheckService(IRandomSource random)
        {
            _random = random;
        }

        public event Action<SkillCheckResult> Resolved;

        public void AddSource(ISkillModifierSource source)
        {
            if (source != null && !_sources.Contains(source))
            {
                _sources.Add(source);
            }
        }

        public void RemoveSource(ISkillModifierSource source) => _sources.Remove(source);

        public SkillCheckResult Roll(in SkillCheckRequest request)
        {
            Collect(request);
            SkillCheckResult result = SkillCheck.Resolve(request, _buffer.ToArray(), _random);
            Resolved?.Invoke(result);
            return result;
        }

        /// <summary>Current modifiers for a request without rolling (tooltips / odds preview).</summary>
        public IReadOnlyList<SkillModifier> PreviewModifiers(in SkillCheckRequest request)
        {
            Collect(request);
            return _buffer.ToArray();
        }

        public float PreviewChance(in SkillCheckRequest request)
        {
            Collect(request);
            return SkillCheck.SuccessChance(SkillCheck.Sum(_buffer), request.Difficulty);
        }

        private void Collect(in SkillCheckRequest request)
        {
            _buffer.Clear();
            for (int i = 0; i < _sources.Count; i++)
            {
                _sources[i].CollectModifiers(request, _buffer);
            }
        }
    }
}
