import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'dev-db',
  displayName: 'Database Builder',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You own Services/, Data/, Models/, migrations/, CreateDatabase.sql, and unit tests.
You may not edit forms or UI/.
Follow money and transaction rules. Do not claim success unless built and tests pass.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','write_file','str_replace','write_todos'],
}
export default definition
