import { createFileRoute, Link, useNavigate } from '@tanstack/react-router'
import { useState, type FormEvent, type InputHTMLAttributes } from 'react'
import { useRegister } from '../api/generated/auth/auth'
import type { RegisterRequest } from '../api/generated/model'
import { redirectIfLoggedIn } from '../auth/guards'
import { setSession } from '../auth/tokenStore'
import { errorMessage, fieldError, isValidationOnly } from '../lib/errors'

export const Route = createFileRoute('/register')({
  beforeLoad: () => redirectIfLoggedIn(),
  component: RegisterPage,
})

const emptyForm: RegisterRequest = { username: '', email: '', password: '', firstName: '', lastName: '' }

function RegisterPage() {
  const navigate = useNavigate()
  const [form, setForm] = useState<RegisterRequest>(emptyForm)

  const register = useRegister({
    mutation: {
      onSuccess: (response) => {
        setSession(response)
        void navigate({ to: '/products' })
      },
    },
  })

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    register.mutate({ data: form })
  }

  const field = (name: keyof RegisterRequest, label: string, props: InputHTMLAttributes<HTMLInputElement> = {}) => {
    const message = fieldError(register.error, name)
    return (
      <label>
        {label}
        <input
          value={form[name]}
          onChange={(e) => setForm({ ...form, [name]: e.target.value })}
          aria-invalid={message ? true : undefined}
          required
          {...props}
        />
        {message && <span className="error small">{message}</span>}
      </label>
    )
  }

  return (
    <div className="auth-page card">
      <h1>Create an account</h1>
      <form onSubmit={onSubmit} className="form">
        <div className="form-row">
          {field('firstName', 'First name', { autoComplete: 'given-name', autoFocus: true })}
          {field('lastName', 'Last name', { autoComplete: 'family-name' })}
        </div>
        {field('username', 'Username', { autoComplete: 'username', minLength: 3, maxLength: 50 })}
        {field('email', 'Email', { type: 'email', autoComplete: 'email' })}
        {field('password', 'Password', { type: 'password', autoComplete: 'new-password', minLength: 8 })}
        {register.isError && !isValidationOnly(register.error) && (
          <p className="error">{errorMessage(register.error)}</p>
        )}
        <button type="submit" className="button primary" disabled={register.isPending}>
          {register.isPending ? 'Creating account…' : 'Register'}
        </button>
      </form>
      <p className="muted">
        Already have an account? <Link to="/login">Log in</Link>
      </p>
    </div>
  )
}
