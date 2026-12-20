// Supabase Auth: Email/Password + Google (no GitHub)
// Setup: add to account.html and tools.html in <head>
// <script src="https://cdn.jsdelivr.net/npm/@supabase/supabase-js@2.120.1"></script>
// <script src="assets/auth.js" defer></script>

let supabaseClient = null;
const rustlabAuth = {
  user: null,
  session: null,
  listeners: [],
  
  async init(supabaseUrl, supabaseKey) {
    if (!supabaseUrl || !supabaseKey) return false;
    const { createClient } = window.supabase;
    supabaseClient = createClient(supabaseUrl, supabaseKey);
    
    // Restore session on page load
    const { data } = await supabaseClient.auth.getSession();
    if (data?.session) {
      this.session = data.session;
      this.user = data.session.user;
      this.notify();
    }
    
    // Listen to auth changes
    supabaseClient.auth.onAuthStateChange((event, session) => {
      this.session = session;
      this.user = session?.user || null;
      this.notify();
    });
    
    return true;
  },
  
  async signUpWithEmail(email, password) {
    if (!supabaseClient) throw new Error('Auth not initialized');
    const { data, error } = await supabaseClient.auth.signUp({
      email,
      password,
      options: { emailRedirectTo: `${window.location.origin}${window.location.pathname}` }
    });
    if (error) throw new Error(error.message);
    return data;
  },
  
  async signInWithEmail(email, password) {
    if (!supabaseClient) throw new Error('Auth not initialized');
    const { data, error } = await supabaseClient.auth.signInWithPassword({ email, password });
    if (error) throw new Error(error.message);
    return data;
  },
  
  async signInWithGoogle() {
    if (!supabaseClient) throw new Error('Auth not initialized');
    const { error } = await supabaseClient.auth.signInWithOAuth({
      provider: 'google',
      options: { redirectTo: `${window.location.origin}/account.html` }
    });
    if (error) throw new Error(error.message);
  },
  
  async signOut() {
    if (!supabaseClient) return;
    const { error } = await supabaseClient.auth.signOut();
    if (error) console.error(error);
  },
  
  isEnabled() {
    return !!supabaseClient;
  },
  
  getCurrentUser() {
    return this.user;
  },
  
  onAuthStateChange(callback) {
    this.listeners.push(callback);
    callback(this.user, this.session);
  },
  
  notify() {
    this.listeners.forEach(cb => cb(this.user, this.session));
  }
};
