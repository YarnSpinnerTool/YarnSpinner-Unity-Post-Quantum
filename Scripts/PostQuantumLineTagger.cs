namespace Yarn.Unity.PQLT
{
    using System.Text;
    using System.Collections.Generic;
    using Org.BouncyCastle.Security;
    using Org.BouncyCastle.Crypto;
    using Org.BouncyCastle.Crypto.Parameters;
    using Org.BouncyCastle.Crypto.Generators;
    using Org.BouncyCastle.Crypto.Signers;
    using Org.BouncyCastle.Asn1.X509;
    using Org.BouncyCastle.Pkcs;
    using Org.BouncyCastle.X509;
    using UnityEngine;
    using UnityEditor;
    using Yarn.Compiler;

    #nullable enable

    /// <summary>
    /// A line tagger that uses the post quantum ML-DSA signing algorithm from the Bouncy Castle project to generate it's keys.
    /// </summary>
    /// <remarks>
    /// Just for the avoidance of doubt: <b>this is a joke</b>.
    /// While this is technically a fully functioning line tagger there is no reason to use it
    /// </remarks>
    public class PostQuantumLineTagger : ILineTagGenerator
    {
        private PostQuantumLineTaggerKeys? keys;
        private const string keyPath = "Assets/importantkeys.asset";
        private HashSet<string> exclusions = new();
        private Dictionary<string, List<ILineTagGenerator.LineTagContext>> lineContexts = new();

        private AsymmetricKeyParameter? privateKey
        {
            get
            {
                if (keys == null)
                {
                    keys = MakeOrLoadKeys();
                }
                
                return PrivateKeyFactory.CreateKey(keys.privateKey);
            }
        }

        public string GenerateLineTag(string node, int lineIndex)
        {
            // checking we have the requisiste info to run the tagger
            if (lineContexts == null)
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but we haven't been given a context");
            }
            if (!lineContexts.TryGetValue(node, out var linesForNode))
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but we have no node with this name");
            }
            if (linesForNode.Count == 0)
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but this list is empty");
            }
            if (lineIndex < 0)
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but the index is out of bounds");
            }
            if (lineIndex >= linesForNode.Count)
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but the index is out of bounds");
            }
            var context = linesForNode[lineIndex];

            if (!string.IsNullOrWhiteSpace(context.LineID))
            {
                throw new ILineTagGenerator.LineTaggingException($"Asked to generate a line at index {lineIndex} for {node} node but the line already has an id: {context.LineID}");
            }

            // now we can generate the id and check if it collides
            var id = $"line:{MakeSignature($"{context.SourceFileName ?? "NO-FILE"}:{node}:{lineIndex}")}";
            if (!exclusions.Contains(id))
            {
                exclusions.Add(id);
                return id;
            }

            // we have a collision
            // so gonna do 10 different attempts to avoid this
            // leaving as soon as we avoid a collision
            // this is terrible, don't ever do this
            for (int i = 0; i < 10; i++)
            {
                id = $"line:{MakeSignature($"{context.SourceFileName ?? "NO-FILE"}:{node}:{lineIndex}:{i}")}";
                if (!exclusions.Contains(id))
                {
                    exclusions.Add(id);
                    return id;
                }
            }

            throw new ILineTagGenerator.LineTaggingException($"Unable to generate a line at index {lineIndex} for {node} node due to too many collisions");
        }

        private string MakeSignature(string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);

            // we sign the input with our key and use that as the basis of our line id
            // btw NEVER actually do something like this, these algorthms aren't meant to be used like this!
            var signer = new MLDsaSigner(MLDsaParameters.ml_dsa_65, true);
            signer.Init(true, privateKey);
            signer.BlockUpdate(data, 0, data.Length);
            var signature = signer.GenerateSignature();

            var hex = System.BitConverter.ToString(signature);
            // turns out these are huge (which makes sense)
            // and full of -'s (which also makes sense)
            // but is pretty annoying, so just removing them and truncating it to 8 characters
            var truncatedHex = hex.Replace("-", "").Substring(0, 8);
            
            return truncatedHex;
        }

        private PostQuantumLineTaggerKeys MakeOrLoadKeys()
        {
            if (keys == null)
            {
                // where possible we try and load the important keys first
                // they are named importantkeys so we should consider them important
                // obviously
                var loadedKeys = AssetDatabase.LoadAssetAtPath<PostQuantumLineTaggerKeys>(keyPath);
                if (loadedKeys != null)
                {
                    return loadedKeys;
                }

                // we don't have any keys yet so will need to generate some
                var random = new SecureRandom();
                var parameters = new MLDsaKeyGenerationParameters(random, MLDsaParameters.ml_dsa_65);

                // keygens used to play cool chiptunes, alas another thing taken from us
                var keygen = new MLDsaKeyPairGenerator();
                keygen.Init(parameters);
                var keyPair = keygen.GenerateKeyPair();

                // GetDerEncoded sounds like an insult
                // "Get der encoded you nerd" etc etc
                var privateKey = PrivateKeyInfoFactory.CreatePrivateKeyInfo(keyPair.Private);
                byte[] privateDerBytes = privateKey.ToAsn1Object().GetDerEncoded();

                SubjectPublicKeyInfo publicKey = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(keyPair.Public);
                byte[] publicDerBytes = publicKey.ToAsn1Object().GetDerEncoded();

                // with our keys now made we can save them to disk for later retrieval
                var newKeys = ScriptableObject.CreateInstance<PostQuantumLineTaggerKeys>();
                newKeys.privateKey = privateDerBytes;
                newKeys.publicKey = publicDerBytes;

                AssetDatabase.CreateAsset(newKeys, keyPath);
                AssetDatabase.SaveAssets();

                return newKeys;
            }
            else
            {
                return keys;
            }
        }

        public void PrepareForLines(Dictionary<string, List<ILineTagGenerator.LineTagContext>> LineContexts, HashSet<string> excludedIDs)
        {
            lineContexts = LineContexts;
            keys = MakeOrLoadKeys();
            exclusions.UnionWith(excludedIDs);
            return;
        }
    }
}