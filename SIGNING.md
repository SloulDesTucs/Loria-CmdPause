# Code signing policy

Current releases are unsigned. The repository is being prepared for a future [SignPath Foundation application](https://signpath.org/apply).

The [public Windows workflow](.github/workflows/build.yml) compiles the launcher, hotkey editor, patcher, and in-game runtime from the tagged commit. The publishing job checks the SHA-256 checksum and publishes the ZIP produced by that run. The same build artifact can serve as the signing input when signing is configured.

The build uses the Windows .NET Framework compiler and the checked-in Mono.Cecil dependency, which retains its license notice. The files under [build/references](build/references) declare the small set of game and Unity APIs needed at compile time. They contain no game implementation and stay out of the release ZIP. At runtime, Loria and Unity supply these APIs from the user's installed game. The [original local build instructions](README.txt) also describe how to compile against that installation.

CmdPause stores its settings and hotkeys locally. It opens the community link or launches the game through the store when requested by the user. The [installation and removal instructions](README.txt) describe the files placed in the game folder, how to restore the original assembly, and where settings are retained.

Before applying, the repository owner needs to document the authors, reviewers, and signing approvers, enforce MFA for those roles, and confirm the Foundation's executable metadata and eligibility requirements. After approval, configure origin verification for the public workflow and require manual approval for production signing. See the [Foundation's terms](https://signpath.org/terms).
