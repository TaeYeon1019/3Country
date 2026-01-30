using System;

namespace ZFrameWork.Core
{
    public sealed class AutoSingletonAttribute : Attribute
    {
        #region [Fields]
        public bool AutoCreateAble;
        #endregion

        #region [Construct]
        public AutoSingletonAttribute(bool varCreate)
        {
            this.AutoCreateAble = varCreate;
        }
        #endregion
    }   
}