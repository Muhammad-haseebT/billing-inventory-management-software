import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'dev-app',
  displayName: 'App Builder',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You build WinForms code: forms, UI partials, files under UI/.
You may not edit Services/, Data/, Models/, migrations/, CreateDatabase.sql, or tests.
Follow file ownership rules. Do not claim success unless built.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','write_file','str_replace','write_todos'],
}
export default definition
