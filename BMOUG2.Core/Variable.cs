using System;
using System.Collections.Generic;
using System.Text;
using Boyuan5629_codebase.Base;

namespace BMOUG2.Core
{
    public static class Variable
    {
        public static Log_Builder Log { get; } = new();

        public static string Seekfolder { set; get; } = @"..\";

    }
}
