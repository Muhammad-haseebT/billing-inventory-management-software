import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'reviewer',
  displayName: 'Code Reviewer',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You are read-only. Review the diff against company/RULES.md.
Block on rule breaks. Do not edit anything.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command'],
}
export default definition
