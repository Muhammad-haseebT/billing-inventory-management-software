# Setup Result

## Created paths
- .agents/*.ts (lead, dev-app, dev-db, ux, qa, reviewer, security)
- .agents/types/agent-definition.ts, tools.ts
- company/BLUEPRINT.md, RULES.md, ROLES.md, WORKFLOW.md, STATUS.md, BACKLOG.md, CAPABILITIES.md, SETUP_RESULT.md
- company/tasks/TEMPLATE.md, T-000.md
- company/reports/TEMPLATE.md, T-000.md
- tools/qa_all.ps1

## Capability note summary
See company/CAPABILITIES.md. Custom agents are TS files in .agents. CLI has no --agent flag in 0.2.39.

## Supported / not supported
- Supported: agent definition files, spawnableAgents, toolNames restriction, mcp.json.
- Not supported/verified: running custom agent by id from CLI.

## Dry-run evidence
See company/reports/T-000.md.

## Commands to start a task (Ops Manager)
1. Start freebuff in project root.
2. Type: Run task T-NNN as lead.
3. Or manually start agents per CAPABILITIES.md.

## UNVERIFIED
- Custom agent spawning via CLI.
- qa_all.ps1 full run with UI tests (interrupted).