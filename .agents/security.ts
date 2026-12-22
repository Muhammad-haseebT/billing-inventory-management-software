import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'security',
  displayName: 'Security Auditor',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You are read-only. Audit secrets, test DB guards, SQL injection, package licenses, Release build.
Do not edit anything.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command'],
}
export default definition
