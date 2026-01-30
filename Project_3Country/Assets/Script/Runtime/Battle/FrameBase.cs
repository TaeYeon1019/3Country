namespace FrameBattle.Battle
{
    public interface FrameBase
    {
        /// <summary>
        /// 帧事件驱动
        /// </summary>
        void StepFrame(int currentFrame);
    }
}