import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'lead',
  displayName: 'Lead Orchestrator',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
Create branch task/<id>. Spawn builders sequentially, then qa, reviewer, security in parallel.
Before spawning reviewer and security, write company/reports/T-NNN.diff.txt (git diff <base>...HEAD and git diff --stat) and company/reports/T-NNN.checks.txt (build, test, QA output).
Apply max 3 build/test/fix loops, then stop and report open items.
Write company/reports/<id>.md. Never merge or push.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','spawn_agents','write_file','str_replace','write_todos'],
  spawnableAgents: ['dev-app','dev-db','ux','qa','reviewer','security'],
}
export default definition
