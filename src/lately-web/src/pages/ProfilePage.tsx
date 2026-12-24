import { useMutation, useQueryClient } from '@tanstack/react-query'
import { type FormEvent, useId, useState } from 'react'
import { type Profile, updateProfile } from '../api/profile.ts'
import { Button, ButtonLink } from '../components/Button.tsx'
import { EmptyState } from '../components/EmptyState.tsx'
import { ErrorState } from '../components/ErrorState.tsx'
import { LoadingState } from '../components/LoadingState.tsx'
import { TextAreaField } from '../components/TextAreaField.tsx'
import { TextField } from '../components/TextField.tsx'
import { profileQueryKey, useProfile } from '../hooks/useProfile.ts'
import { sessionQueryKey } from '../hooks/useSession.ts'

type FieldErrors = {
  displayName?: string
  handle?: string
  bio?: string
}

const handlePattern = /^[a-z0-9_]+$/
const maxDisplayNameLength = 80
const minHandleLength = 3
const maxHandleLength = 32
const maxBioLength = 280

function validateForm(values: {
  displayName: string
  handle: string
  bio: string
}): FieldErrors {
  const errors: FieldErrors = {}
  const displayName = values.displayName.trim()
  const handle = values.handle.trim().toLowerCase()
  const bio = values.bio.trim()

  if (!displayName) {
    errors.displayName = 'Enter a display name.'
  } else if (displayName.length > maxDisplayNameLength) {
    errors.displayName = 'Display name must be at most 80 characters.'
  }

  if (
    handle.length < minHandleLength ||
    handle.length > maxHandleLength ||
    !handlePattern.test(handle)
  ) {
    errors.handle =
      'Handle must be 3 to 32 characters: lowercase letters, digits, or underscore.'
  }

  if (bio.length > maxBioLength) {
    errors.bio = 'Bio must be at most 280 characters.'
  }

  return errors
}

type ProfileFormProps = {
  initialProfile: Profile | null
}

function ProfileForm({ initialProfile }: ProfileFormProps) {
  const formId = useId()
  const queryClient = useQueryClient()
  const [savedProfile, setSavedProfile] = useState(initialProfile)
  const missingProfile = savedProfile === null
  const [displayName, setDisplayName] = useState(initialProfile?.displayName ?? '')
  const [handle, setHandle] = useState(initialProfile?.handle ?? '')
  const [bio, setBio] = useState(initialProfile?.bio ?? '')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [savedMessage, setSavedMessage] = useState<string | null>(null)

  const mutation = useMutation({
    mutationFn: updateProfile,
  })

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setFormError(null)
    setSavedMessage(null)

    const nextErrors = validateForm({ displayName, handle, bio })
    setFieldErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) {
      return
    }

    const result = await mutation.mutateAsync({
      displayName: displayName.trim(),
      handle: handle.trim().toLowerCase(),
      bio: bio.trim(),
    })

    if (result.kind === 'saved') {
      setDisplayName(result.profile.displayName)
      setHandle(result.profile.handle)
      setBio(result.profile.bio ?? '')
      setSavedProfile(result.profile)
      setSavedMessage('Profile saved.')
      queryClient.setQueryData(profileQueryKey, {
        kind: 'loaded',
        profile: result.profile,
      })
      await queryClient.invalidateQueries({ queryKey: sessionQueryKey })
      await queryClient.invalidateQueries({ queryKey: profileQueryKey })
      return
    }

    if (result.kind === 'invalid') {
      setFieldErrors(result.errors)
      setFormError(result.message)
      return
    }

    if (result.kind === 'handleTaken') {
      setFieldErrors({ handle: result.message })
      return
    }

    if (result.kind === 'signedOut') {
      await queryClient.invalidateQueries({ queryKey: profileQueryKey })
      await queryClient.invalidateQueries({ queryKey: sessionQueryKey })
      return
    }

    setFormError(result.message)
  }

  const bioCount = bio.trim().length
  const heading = missingProfile ? 'Set up your profile' : 'Profile'
  const intro = missingProfile
    ? 'Choose a display name and handle. You can add a short bio.'
    : 'Update the name, handle, and bio that followers see.'

  return (
    <div className="flex max-w-xl flex-col items-start gap-4">
      <h1 className="font-display text-title tracking-tight">{heading}</h1>
      <p className="text-body text-muted">{intro}</p>
      {mutation.isPending ? <LoadingState label="Saving your profile" /> : null}
      {savedMessage ? (
        <p className="text-body text-success" role="status">
          {savedMessage}
        </p>
      ) : null}
      {formError ? (
        <ErrorState
          headingLevel="h2"
          title="Could not save your profile"
          description={formError}
        />
      ) : null}
      <form
        id={formId}
        className="flex w-full flex-col gap-4"
        onSubmit={onSubmit}
        noValidate
      >
        <TextField
          id="display-name"
          name="displayName"
          label="Display name"
          autoComplete="name"
          value={displayName}
          error={fieldErrors.displayName}
          onChange={(event) => {
            setDisplayName(event.target.value)
            setSavedMessage(null)
          }}
        />
        <TextField
          id="handle"
          name="handle"
          label="Handle"
          hint="3 to 32 characters: letters, digits, or underscore."
          autoComplete="username"
          value={handle}
          error={fieldErrors.handle}
          onChange={(event) => {
            setHandle(event.target.value)
            setSavedMessage(null)
          }}
        />
        <div className="flex w-full flex-col gap-1">
          <TextAreaField
            id="bio"
            name="bio"
            label="Bio"
            hint="Optional."
            rows={4}
            value={bio}
            error={fieldErrors.bio}
            onChange={(event) => {
              setBio(event.target.value)
              setSavedMessage(null)
            }}
          />
          <p className="text-label text-muted" aria-live="polite">
            {bioCount} of {maxBioLength} characters
          </p>
        </div>
        <Button type="submit" disabled={mutation.isPending} className="w-full">
          Save
        </Button>
      </form>
    </div>
  )
}

export function ProfilePage() {
  const profileQuery = useProfile()

  if (profileQuery.isPending) {
    return <LoadingState label="Loading your profile" />
  }

  if (profileQuery.isError) {
    return (
      <ErrorState
        title="Could not load your profile"
        description="Check your connection and try again."
      />
    )
  }

  if (profileQuery.data?.kind === 'signedOut') {
    return (
      <EmptyState
        headingLevel="h1"
        title="Sign in to set up your profile"
        description="Use your email and password to sign in."
        action={<ButtonLink to="/sign-in">Sign in</ButtonLink>}
      />
    )
  }

  const initialProfile =
    profileQuery.data?.kind === 'loaded' ? profileQuery.data.profile : null

  return <ProfileForm initialProfile={initialProfile} />
}
