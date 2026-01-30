using Unity.VisualScripting;
using UnityEditorInternal;

namespace FrameBattle.Battle.Utils
{
    public class LCGRandom
    {
        // LCG 配置（glibc经典参数，跨语言通用）
        // 模数
        private const int LcgM = 2 ^ 32;
        // 乘数
        private const int LcgA = 1103515245;
        // 增量
        private const int LcgC = 12345;

        // 初始种子
        private int _lcgSeed = 0;

        private static LCGRandom _instance;
        public static LCGRandom GetInstance()
        {
            _instance ??= new LCGRandom();

            return _instance;
        }

        // 初始化种子
        public int CreateSeed(int initSeed)
        {
            _lcgSeed = initSeed % LcgM;
            return _lcgSeed;
        }
        
        // 获取下一个整数随机数 (0 ~ m-1)
        public int NextInt()
        {
            _lcgSeed = (LcgA * _lcgSeed + LcgC) % LcgM;
            return _lcgSeed;
        }

        // 获取 [0, 1) 浮点数
        public float NextFloat()
        {
            return NextInt() / LcgM;
        }

        public int NextRange(int min, int max)
        {
            var temp = NextInt();
            return min + (temp % (max - min + 1));
        }
    }
}