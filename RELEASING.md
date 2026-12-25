# Release checklist

## Before a public preview

- Confirm ownership and MPL-2.0 licensing of the engine, scripts and changes.
  Verify external dependency licenses and notices separately. Never include a
  commercial client or a third-party binary in the signing input.
- Audit all branches, tags, commits, author addresses, Actions logs, artifacts,
  issues and release notes before making any repository public. Enable MFA for
  all team members, review branch protections and enable private reporting.
- Review all changes including CI pins. Test a clean standard-user installation
  with the documented library and a real Windows machine. Record only sanitized
  test conclusions. Do not publish hardware dumps.
- Release only a reviewed commit with successful Windows CI. The current CI
  checks metadata, CLI argument handling and missing dependency behavior.
  It does not test real hardware. Download the matching artifact and verify the
  EXE hash against the job summary. The artifact ZIP digest differs.
- Publish a standalone release with its matching source tag, dependency and
  usage instructions, privacy and uninstall information, signing status, hash
  and a **Code signing policy** link to README.md#code-signing-policy.
  Keep the matching source accessible to binary recipients. Document real
  usage and maintenance. CI artifacts alone are not a public release.

## SignPath application and signing boundary

Review [conditions](https://signpath.org/terms) and [apply](https://signpath.org/apply).
Disclose the proprietary client and planned redistribution. Obtain clarification
on commercial bundling before shipping together. Never apply the Foundation
signature to the private client or imply its endorsement.

After acceptance only, add the required attribution to the signing policy
with links to SignPath.io and SignPath Foundation. Keep named team roles
current. Configure [build provenance](https://docs.signpath.io/trusted-build-systems/github)
for this repository only. Restrict signing to reviewed release refs and
require a trusted human approver for every request. Never expose signing
credentials to pull requests.

The unsigned artifact is a ZIP containing exactly NyxSensors.exe. Configure
the service to reject additional files and sign only this PE. Enforce product
NYX Sensor Engine, product version 0.1.0 and file version 0.1.0.0 for this
preview. The workflow step upload-unsigned-artifact supplies the artifact ID.
No signing service is active. Verify the returned Authenticode chain, expected
publisher and timestamp on Windows. Compute a NEW digest for the signed EXE.
Never replace the signed executable with a local rebuild.
