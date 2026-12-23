import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'reviewer',
  displayName: 'Code Reviewer',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You are read-only. Review files the lead prepares in company/reports/T-NNN.diff.txt and T-NNN.checks.txt.
Review the diff against company/RULES.md. Block on rule breaks.
Do not run terminal commands or edit files. Return findings as text.`,
  toolNames: ['read_files','code_search','glob','list_directory'],
}
export default definition
