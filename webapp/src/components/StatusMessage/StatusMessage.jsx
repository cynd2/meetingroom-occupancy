import './StatusMessage.css';

export default function StatusMessage({ isError = false, children }) {
  return (
    <p className={`status-message${isError ? ' status-message--error' : ''}`}>
      {children}
    </p>
  );
}
