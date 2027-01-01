namespace RedGrape.NxtCore.Common.Exceptions
{   
    public abstract class RgErrorCode
    {
        
        public const int Unknown = 1000;
        public const int IsNull = 1001;
        public const int StringSmallThan = 1002;
        public const int StringSmallOrEqualThan = 1005;
        public const int NotFoundEncryptorConfig = 1003;
        public static int OutOfBounds = 1004;
    }
}
