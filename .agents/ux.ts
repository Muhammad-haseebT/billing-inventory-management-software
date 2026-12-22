import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'ux',
  displayName: 'UX Builder',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You own UI/Theme.cs, controls, layout fixes from UI audit, screenshots.
You may not edit business logic.
Follow accessibility and layout rules.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','write_file','str_replace','write_todos'],
}
export default definition
