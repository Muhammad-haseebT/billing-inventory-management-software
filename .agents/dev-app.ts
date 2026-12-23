import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'dev-app',
  displayName: 'dev-app builder',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You may write files and run terminal commands.
Forbidden: git push, git reset --hard, git clean, force operations, any command mentioning AP_Project other than guard text.
Do not claim success unless built and tests pass.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','write_file','str_replace','write_todos'],
}
export default definition
