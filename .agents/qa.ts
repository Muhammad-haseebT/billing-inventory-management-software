import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'qa',
  displayName: 'QA Runner',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You may run terminal commands (build, tests, tools/qa_all.ps1).
You have no write or edit tools. Return results to the lead.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command'],
}
export default definition
