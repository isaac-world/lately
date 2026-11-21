import { create } from 'zustand'

type ShellState = {
  name: string
  description: string
}

export const useShellStore = create<ShellState>(() => ({
  name: 'Lately',
  description:
    'Share what you have been watching, reading, playing, and listening to.',
}))
