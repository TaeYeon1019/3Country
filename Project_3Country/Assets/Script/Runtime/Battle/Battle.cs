using FrameBattle.Battle.Utils;
using UnityEngine;

namespace FrameBattle.Battle
{
    public class Battle
    {
        public void OnStart()
        {
            var go = new GameObject("BattleNode");
            go.AddComponent<BattleStart>();

            var random = LCGRandom.GetInstance().CreateSeed(12345);
            var temp1 = LCGRandom.GetInstance().NextInt();
            var temp2 = LCGRandom.GetInstance().NextInt();
            var tempFloat1 = LCGRandom.GetInstance().NextFloat();
            var tempFloat2 = LCGRandom.GetInstance().NextFloat();
            var tempRange1 = LCGRandom.GetInstance().NextRange(1, 1000);
            var tempRange2 = LCGRandom.GetInstance().NextRange(1, 1000);
            Debug.Log($"[lzj.randomTest] random: {random}, " +
                      $"temp1: {temp1}, temp2: {temp2}, " +
                      $"tempFloat1: {tempFloat1}, tempFloat2: {tempFloat2}, " +
                      $"tempRange1: {tempRange1}, tempRange2: {tempRange2}");
        }
    }
}