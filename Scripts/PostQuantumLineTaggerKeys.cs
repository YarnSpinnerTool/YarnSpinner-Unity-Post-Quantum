namespace Yarn.Unity.PQLT
{
    using UnityEngine;

    /// <summary>
    /// A scriptable object for holding any keys generated as part of the <see cref="PostQuantumLineTagger"/> tagging process.
    /// </summary>
    /// <remarks>
    /// In general you shouldn't make instances of this as only one will exist (<c>Assets/importantkeys.asset</c>) and the tagger will make it.
    /// </remarks>
    public class PostQuantumLineTaggerKeys : ScriptableObject
    {
        public byte[] privateKey;
        public byte[] publicKey;
    }
}