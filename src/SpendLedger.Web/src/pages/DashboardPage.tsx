import { Container, Typography, Paper, Grid, Box } from '@mui/material';
import { useMe } from '../hooks/useAuth';

export const DashboardPage = () => {
  const { data: user } = useMe();

  return (
    <Container maxWidth="lg">
      <Typography variant="h4" gutterBottom>
        Dashboard
      </Typography>
      <Box sx={{ mt: 3 }}>
        <Grid container spacing={3}>
          <Grid size={{ xs: 12, md: 3 }}>
            <Paper sx={{ p: 2, textAlign: 'center' }}>
              <Typography variant="h6" color="text.secondary">
                Income
              </Typography>
              <Typography variant="h4">₹0</Typography>
            </Paper>
          </Grid>
          <Grid size={{ xs: 12, md: 3 }}>
            <Paper sx={{ p: 2, textAlign: 'center' }}>
              <Typography variant="h6" color="text.secondary">
                Expenses
              </Typography>
              <Typography variant="h4">₹0</Typography>
            </Paper>
          </Grid>
          <Grid size={{ xs: 12, md: 3 }}>
            <Paper sx={{ p: 2, textAlign: 'center' }}>
              <Typography variant="h6" color="text.secondary">
                Delta
              </Typography>
              <Typography variant="h4">₹0</Typography>
            </Paper>
          </Grid>
          <Grid size={{ xs: 12, md: 3 }}>
            <Paper sx={{ p: 2, textAlign: 'center' }}>
              <Typography variant="h6" color="text.secondary">
                Needs %
              </Typography>
              <Typography variant="h4">0%</Typography>
            </Paper>
          </Grid>
        </Grid>
        <Paper sx={{ p: 3, mt: 3 }}>
          <Typography variant="h6" gutterBottom>
            Welcome, {user?.displayName || user?.email}!
          </Typography>
          <Typography variant="body1" color="text.secondary">
            This is your financial command center. Start by adding transactions
            or importing your existing data.
          </Typography>
        </Paper>
      </Box>
    </Container>
  );
};
