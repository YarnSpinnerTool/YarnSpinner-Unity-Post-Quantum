![Yarn Spinner Post Quantum](.github/YarnSpinnerPostQuantum.jpg)

# Post Quantum Line Tagger for Yarn Spinner for Unity

This package contains a [custom Line Tagger](https://yarnspinner.dev/docs/unity/06-localisation-and-assets/01-localising-your-game/#1-add-line-tags), and associated Unity support infrastructure, to use the post-quantum ML-DSA algorthm to generate line tags.

Finally Yarn Spinner has entered the Post-Quantum era!

[Learn more on the Yarn Spinner blog](https://yarnspinner.dev/blog/post-quantum/).

## Installing

You can install the package as a git package through the [Unity Package Manager](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/managing-packages-window/upm-ui-actions/upm-ui-giturl).
The URL for this package is `https://github.com/YarnSpinnerTool/YarnSpinner-Unity-Post-Quantum.git`.

## Configuring

1. Select the Yarn Project you want to tag.
2. In the Inspector enable the **use custom line tagging** option
3. In the dropdown select `Yarn.Unity.PQLT.PostQuantumLineTagger`
4. Click **Apply**

## Using

1. Select the Yarn Project you want to tag.
2. In the Inspector click the **Add Line Tags to Yarn Scripts** button
3. Enjoy your post-quantum gorgeous line tags!

### Post-Quantum Keys and You

The first time the tagger runs it will save the public and private keys into an ScriptableObject called `importantkeys.asset`.
These are kept together because they don't like to be alone.
Whenever the tagger runs it will use the keys contained within this file, however if you delete them then a new set of important keys will be generated automatically for you.

## FAQ

**Is this a joke?**

Yes.

**Can I actually use this?**

Yes.

**Should I use this?**

No.

## Third Party

This code uses the [Bouncy Castle](https://www.bouncycastle.org) cryptography project implementations of the ML-DSA algorithm and associated elements, available under an [MIT license](https://www.bouncycastle.org/licence.html).
The DLL for Bouncy Castle was downloaded from [Nuget](https://www.nuget.org/packages/BouncyCastle.Cryptography/) and included as-is.