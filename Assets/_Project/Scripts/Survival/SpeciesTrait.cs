using System;

namespace Furtardew.Survival
{
    /// <summary>Ecological instincts that clash with barracks discipline.</summary>
    [Flags]
    public enum SpeciesTrait
    {
        None = 0,
        Nocturnal = 1 << 0,   // 야행성: 야간 판정 보너스, 낮 근무 페널티
        Hibernator = 1 << 1,  // 동면: 겨울 정신력/체력 감소
        Burrower = 1 << 2,    // 땅굴 파기
        Shedder = 1 << 3,     // 털갈이: 봄 위생 검열
        Carnivore = 1 << 4,   // 육식: 짬밥만 먹으면 정신력 감소 가속
        Howler = 1 << 5,      // 하울링: 정신력 바닥 시 폭주 소음
        KeenNose = 1 << 6,    // 예민한 코: 냄새 판정 보너스
        Climber = 1 << 7,     // 등반
        LockPicker = 1 << 8,  // 섬세한 앞발
    }
}
