using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    [Serializable]
    public sealed class FrameField
    {
        public string name = "";
        [Min(0)] public int symbols;
        [Min(0)] public int bits;
        public string notes = "";
    }

    [Serializable]
    public sealed class FrameGate
    {
        public string id = "";
        public string description = "";
        public string condition = "";
    }

    /// <summary>
    /// Production Bible §L.4.1 frame-layout asset. The four canon layouts in
    /// Story Bible §J.5 must each close at 64 symbols and 384 bits; the
    /// validator enforces that arithmetic.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Frame", fileName = "FRM_")]
    public sealed class FrameDefinition : ScriptableObject
    {
        public string id = "";
        public string displayName = "";
        public string frameTypeCode = "";
        [Min(0)] public int symbolCount = 64;
        [Min(0)] public int bitCount = 384;
        [Min(0)] public int demand;
        public string canonSource = "";
        public List<FrameField> fields = new List<FrameField>();
        public List<FrameGate> gates = new List<FrameGate>();

        public int SymbolTotal
        {
            get
            {
                int total = 0;
                for (int i = 0; i < fields.Count; i++)
                    if (fields[i] != null) total += fields[i].symbols;
                return total;
            }
        }

        public int BitTotal
        {
            get
            {
                int total = 0;
                for (int i = 0; i < fields.Count; i++)
                    if (fields[i] != null) total += fields[i].bits;
                return total;
            }
        }
    }
}
