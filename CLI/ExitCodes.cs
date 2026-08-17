namespace BMOUG2.CLI
{
    public static class ExitCodes
    {
        public const int Success = 0;
        public const int UnknownError = 1;
        public const int InvalidArgument = 2;
        public const int MissingPlayerName = 3;
        public const int MissingUUID = 4;
        public const int InvalidPlayerName = 5;
        public const int ServerNotFound = 6;
        public const int WhitelistNotFound = 7;
        public const int WriteFailed = 8;
        public const int FileSystemError = 9;
        public const int LanguageLoadFailed = 10;
        public const int ConfigLoadFailed = 11;
    }
}
