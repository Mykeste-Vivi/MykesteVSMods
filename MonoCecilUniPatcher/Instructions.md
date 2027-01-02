## DISCLAIMER
### Only share patched mods you have <strong>PERMISSION</strong> to share and post. <strong>ENSURE</strong> that you are <strong>NOT</strong> breaking any licenses.
### Back up your original mods before use.
### This only changes members and properties of a selected class, you may have to run the tool a few times to completely patch a .dll.

---

<br>
<br>
<br>

# The Magnificent MonoCecil Unipatchinator

This tool is intended to patch API name mismatches from earlier versions of VintageStory to later versions.

For example, the Butchering 1.23 Patcher was intended to change. "SupressDefaultAnimation" to "SuppressDefaultAnimation". As per the API changes.

What I had written however, doesn't actually work properly, and my rampant, alcohol, and caffeine fueled research rampage sent me down the rabbit hole of patching methods, where I eventually stumbled upon Mono.Cecil.

Which lead to this.

<br>
<br>
<br>

# The actual instructions 

0. NuGet Mono.Cecil or link to the one in the VintageStory Lib folder. (It downloads Mono.Cecil by default if you don't want it to do that, link the Mono.Cecil in the VS Lib folder.)

1. Download the whole bit, yes the entire MonoCecilUnpatcher folder.

2. Extract your mod-to-be-patched from its ZIP folder.

2. Open the Unipatcher up in your terminal or IDE.

4. Use the command `dotnet run -- "<1>" "<2>" "<3>" "<4>" "<5>" "<6>".` Replacing each number with...

    1. The path to the mods original .dll

    2. Where you want the patched .dll (Make sure to include a filename on the end of your path, to name your patched .dll)

    3. Your VintaeStory install folder

    4. The Class that contains the broken member or property. 
    `IE. Vintagestory.API.Common.AnimationMetaData`

    5. The old and broken member name. 
    `IE. "SupressDefaultAnimation"`

    6. The new and fixed member name.
    `IE. "SuppressDefaultAnimation"`

4. Replace the old .dll with the new patched .dll

5. Zip up the extracted and patched mod, and replace it the old .zip with the new .zip.